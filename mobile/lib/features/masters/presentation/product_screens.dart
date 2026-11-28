import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/supabase/rpc_result.dart';
import '../../../core/widgets/list_row.dart';
import '../../../core/widgets/paged_list.dart';
import '../../../core/widgets/search_list.dart';
import '../../../core/widgets/single_flight.dart';
import '../application/master_providers.dart';
import '../data/master_repositories.dart';
import '../domain/master_models.dart';
import 'master_search.dart';
import 'unit_screens.dart';

/// Product Master of the locked company.
class ProductsScreen extends ConsumerStatefulWidget {
  const ProductsScreen({super.key});

  @override
  ConsumerState<ProductsScreen> createState() => _ProductsScreenState();
}

class _ProductsScreenState extends ConsumerState<ProductsScreen> {
  int _reload = 0;

  /// The list shown: the products, or the product groups (a group opens what is in it).
  bool _groups = false;

  Future<void> _open(int id) async {
    final saved = await Navigator.of(context).push<Object>(MaterialPageRoute(builder: (_) => ProductFormScreen(id: id)));
    if (saved != null) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(productRepositoryProvider);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Products'),
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(56),
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
            child: SegmentedButton<bool>(
              key: const Key('productsOrGroups'),
              segments: const [
                ButtonSegment(value: false, label: Text('Products'), icon: Icon(Icons.inventory_2_outlined)),
                ButtonSegment(value: true, label: Text('Groups'), icon: Icon(Icons.folder_outlined)),
              ],
              selected: {_groups},
              onSelectionChanged: (v) => setState(() => _groups = v.first),
            ),
          ),
        ),
      ),
      body: _groups
          ? SearchList<MasterOption>(
              key: const Key('productGroups'),
              hint: 'Group name or code',
              reload: _reload,
              empty: 'No groups yet',
              load: repo.groupList,
              itemBuilder: (context, g) => ListRow(key: Key('productGroup-${g.id}'), title: g.name, subtitle: g.detail,
                  trailing: IconButton(key: Key('editProductGroup-${g.id}'), tooltip: 'Edit group', icon: const Icon(Icons.edit_outlined),
                      onPressed: () => _editGroup(g.id)),
                  onTap: () => _openGroup(g)),
            )
          // A page at a time: a shop's thousands of products scroll as smoothly as a few.
          : PagedSearchList<MasterOption>(
              hint: 'Name, code or barcode',
              bottomPadding: 88, // clear of the New button
              reload: _reload,
              load: (q, after) => repo.page(q, after: after),
              itemBuilder: (context, p) => ListRow(key: Key('product-${p.id}'), title: p.name, subtitle: p.detail, onTap: () => _open(p.id)),
            ),
      floatingActionButton: FloatingActionButton.extended(onPressed: _new, icon: const Icon(Icons.add), label: const Text('New')),
    );
  }

  Future<void> _editGroup(int id) async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => ProductGroupFormScreen(id: id)));
    if (saved == true && mounted) setState(() => _reload++);
  }

  Future<void> _openGroup(MasterOption g) async {
    await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ProductGroupScreen(group: g)));
    if (mounted) setState(() => _reload++);
  }

  /// New: the user picks a product or a group, and that form opens.
  Future<void> _new() async {
    final group = await showModalBottomSheet<bool>(
      context: context,
      builder: (context) => SafeArea(
        child: Column(mainAxisSize: MainAxisSize.min, children: [
          ListTile(leading: const Icon(Icons.inventory_2_outlined), title: const Text('New product'), onTap: () => Navigator.pop(context, false)),
          ListTile(leading: const Icon(Icons.create_new_folder_outlined), title: const Text('New group'), onTap: () => Navigator.pop(context, true)),
        ]),
      ),
    );
    if (group == null || !mounted) return;
    if (group) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => const ProductGroupFormScreen()));
      if (mounted) setState(() => _reload++);
    } else {
      await _open(0);
    }
  }
}

/// A product group's contents: its own groups first, then its products; a group opens the same way, a product its form.
class ProductGroupScreen extends ConsumerStatefulWidget {
  const ProductGroupScreen({super.key, required this.group});

  final MasterOption group;

  @override
  ConsumerState<ProductGroupScreen> createState() => _ProductGroupScreenState();
}

class _ProductGroupScreenState extends ConsumerState<ProductGroupScreen> {
  int _reload = 0;

  /// The name as last saved here.
  String? _name;

  Future<void> _edit() async {
    final saved = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => ProductGroupFormScreen(id: widget.group.id)));
    if (saved != true || !mounted) return;
    final g = await ref.read(productRepositoryProvider).loadGroup(widget.group.id);
    if (mounted) setState(() => _name = g?.name);
  }

  Future<void> _open(MasterOption o) async {
    if (o.tag == 1) {
      await Navigator.of(context).push(MaterialPageRoute(builder: (_) => ProductGroupScreen(group: o)));
      return;
    }
    final saved = await Navigator.of(context).push<Object>(MaterialPageRoute(builder: (_) => ProductFormScreen(id: o.id)));
    if (saved != null && mounted) setState(() => _reload++);
  }

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(productRepositoryProvider);
    return Scaffold(
      appBar: AppBar(title: Text(_name ?? widget.group.name), actions: [
        IconButton(key: const Key('editProductGroup'), tooltip: 'Edit group', icon: const Icon(Icons.edit_outlined), onPressed: _edit),
      ]),
      body: SearchList<MasterOption>(
        hint: 'Name or code',
        reload: _reload,
        empty: 'Nothing in this group yet',
        load: (q) => repo.inGroup(widget.group.id, q),
        itemBuilder: (context, o) => ListRow(
          key: Key('inGroup-${o.id}'),
          title: o.name,
          trailing: o.tag == 1 ? const Icon(Icons.folder_outlined) : null,
          subtitle: o.detail,
          onTap: () => _open(o),
        ),
      ),
    );
  }
}

/// A product group: name, code, the group it sits under, its product type and whether it is active; id 0 is a new
/// one. A group with products or groups in it keeps its place (it moves in the web app).
class ProductGroupFormScreen extends ConsumerStatefulWidget {
  const ProductGroupFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<ProductGroupFormScreen> createState() => _ProductGroupFormScreenState();
}

class _ProductGroupFormScreenState extends ConsumerState<ProductGroupFormScreen> {
  late final Future<ProductGroupInput> _loading = widget.id == 0 ? ref.read(productRepositoryProvider).newGroup() : _stored();

  Future<ProductGroupInput> _stored() async {
    final g = await ref.read(productRepositoryProvider).loadGroup(widget.id);
    if (g == null) throw StateError('This group is no longer in the Product Master.');
    return g;
  }
  ProductGroupInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(productRepositoryProvider).saveGroup(_input!);
      if (!mounted) return;
      if (r.ok) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Group ${_input!.name.trim()} saved')));
        Navigator.of(context).pop(true);
        return;
      }
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final lookups = ref.watch(lookupRepositoryProvider);
    final products = ref.watch(productRepositoryProvider);
    return FutureBuilder<ProductGroupInput>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError) return Scaffold(appBar: AppBar(), body: Center(child: Text(errorMessage(snap.error!))));
        final g = _input ??= snap.data!;
        String? err(String f) => _result?.error(f);
        return Scaffold(
          appBar: AppBar(title: Text(g.id == 0 ? 'New group' : 'Edit group'), actions: [
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
          ]),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              FormText(label: 'Name', initial: g.name, error: err('name'), capitalization: TextCapitalization.words, onChanged: (v) => g.name = v),
              if (g.id != 0) ...[
                const SizedBox(height: 12),
                FormText(label: 'Code', initial: g.code, error: err('code'), onChanged: (v) => g.code = v),
                const SizedBox(height: 12),
                FormText(label: 'Print name', initial: g.printName, error: err('printName'), onChanged: (v) => g.printName = v),
              ],
              // The top group sits under nothing; a group with items in it keeps its place.
              if (g.id != 1) ...[
                const SizedBox(height: 12),
                if (g.hasItems)
                  InputDecorator(
                    decoration: InputDecoration(labelText: 'Under group', errorText: err('parentId'),
                        helperText: 'It has products or groups in it: move it in the web app.', border: const OutlineInputBorder()),
                    child: Text(g.parent?.name ?? ''),
                  )
                else
                  MasterField(label: 'Under group', value: g.parent, errorText: err('parentId'), search: products.groups,
                      onChanged: (v) => setState(() => g.parent = v)),
              ],
              const SizedBox(height: 12),
              MasterField(label: 'Product type', value: g.productType, errorText: err('productTypeId'), search: lookups.productTypes,
                  onChanged: (v) => setState(() => g.productType = v)),
              if (g.id != 0)
                SwitchListTile(
                  contentPadding: EdgeInsets.zero,
                  title: const Text('Active'),
                  value: g.isActive,
                  onChanged: (v) => setState(() => g.isActive = v),
                ),
              const SizedBox(height: 16),
              FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
            ],
          ),
        );
      },
    );
  }
}

/// A product with its base unit, an optional conversion unit and its selling / buying rates; id 0 is a new one.
class ProductFormScreen extends ConsumerStatefulWidget {
  const ProductFormScreen({super.key, this.id = 0});

  final int id;

  @override
  ConsumerState<ProductFormScreen> createState() => _ProductFormScreenState();
}

class _ProductFormScreenState extends ConsumerState<ProductFormScreen> with SingleFlight {
  late final Future<ProductInput?> _loading =
      widget.id == 0 ? ref.read(productRepositoryProvider).newProduct() : ref.read(productRepositoryProvider).load(widget.id);
  ProductInput? _input;
  RpcResult? _result;
  bool _busy = false;

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    setState(() => _busy = true);
    try {
      final r = await ref.read(productRepositoryProvider).save(_input!);
      if (!mounted) return;
      if (r.ok) {
        // The saved product, for a voucher line's "New product" (MasterField.create) to pick.
        Navigator.of(context).pop(MasterOption(id: r.id ?? _input!.id, name: _input!.name.trim()));
        return;
      }
      setState(() => _result = r);
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
    } catch (e) {
      if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  /// The server refuses a product a voucher or rate still uses, and says so.
  Future<void> _delete() => singleFlight('_delete', () async {
      final yes = await showDialog<bool>(
        context: context,
        builder: (c) => AlertDialog(
          title: const Text('Delete product?'),
          content: Text(_input!.name),
          actions: [TextButton(onPressed: () => Navigator.pop(c, false), child: const Text('No')), FilledButton(onPressed: () => Navigator.pop(c, true), child: const Text('Delete'))],
        ),
      );
      if (yes != true || !mounted) return;
      setState(() => _busy = true);
      try {
        final r = await ref.read(productRepositoryProvider).delete(_input!.id);
        if (!mounted) return;
        if (r.ok) {
          Navigator.of(context).pop(true);
        } else {
          ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(r.summary)));
        }
      } catch (e) {
        if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(errorMessage(e))));
      } finally {
        if (mounted) setState(() => _busy = false);
      }
  });

  @override
  Widget build(BuildContext context) {
    final lookups = ref.watch(lookupRepositoryProvider);
    final products = ref.watch(productRepositoryProvider);
    return FutureBuilder<ProductInput?>(
      future: _loading,
      builder: (context, snap) {
        if (snap.connectionState != ConnectionState.done) return const Scaffold(body: Center(child: CircularProgressIndicator()));
        if (snap.hasError || snap.data == null) {
          return Scaffold(appBar: AppBar(), body: Center(child: Text(snap.hasError ? errorMessage(snap.error!) : 'Product not found.')));
        }
        return _form(context, lookups, products, _input ??= snap.data!);
      },
    );
  }

  Widget _form(BuildContext context, LookupRepository lookups, ProductRepository products, ProductInput p) {
    String? err(String f) => _result?.error(f);
    Widget gap() => const SizedBox(height: 12);
    return Scaffold(
      appBar: AppBar(title: Text(p.id == 0 ? 'New product' : 'Edit product'), actions: [
        if (p.id != 0) IconButton(tooltip: 'Delete', icon: const Icon(Icons.delete_outline), onPressed: _busy ? null : _delete),
        IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
      ]),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          FormText(label: 'Name', initial: p.name, error: err('name'), capitalization: TextCapitalization.words, onChanged: (v) => p.name = v),
          gap(),
          MasterField(label: 'Group', value: p.parent, errorText: err('parentId'), search: products.groups, onChanged: (v) => setState(() => p.parent = v)),
          gap(),
          MasterField(label: 'Product type', value: p.productType, errorText: err('productTypeId'), search: lookups.productTypes,
              onChanged: (v) => setState(() => p.productType = v)),
          gap(),
          MasterField(label: 'Category', value: p.category, errorText: err('categoryId'), search: lookups.productCategories,
              onChanged: (v) => setState(() => p.category = v)),
          gap(),
          // Read-only: a new product takes the default (ProductDefaults), a stored one keeps its own.
          MasterField(label: 'Valuation method', value: p.valuationMethod, errorText: err('valuationMethodId'), search: lookups.valuationMethods,
              enabled: false, onChanged: (_) {}),
          gap(),
          FormText(label: 'HSN code', initial: p.hsnCode, error: err('hsnCode'), keyboard: TextInputType.number, onChanged: (v) => p.hsnCode = v),
          gap(),
          MasterField(key: const Key('productTax'), label: 'Tax', value: p.tax, errorText: err('taxId'), search: lookups.taxRates,
              onChanged: (v) => setState(() => p.tax = v)),
          gap(),
          MasterField(label: 'Base unit', value: p.baseUnit, errorText: err('baseUnitId'), search: lookups.units, onChanged: (v) => setState(() => p.baseUnit = v),
              create: (context) => Navigator.of(context).push<MasterOption>(MaterialPageRoute(builder: (_) => const UnitFormScreen()))),
          gap(),
          // Code, print description, barcode, conversion unit and price book are not shown: a stored product keeps them
          // as they are, a new one leaves them blank and takes price book 1. Errors on them still show in the snack bar.
          Row(children: [
            Expanded(child: FormText(label: 'Selling rate', initial: _figure(p.sellingRate), error: err('sellingRates'), keyboard: const TextInputType.numberWithOptions(decimal: true),
                onChanged: (v) => p.sellingRate = parseAmount(v))),
            const SizedBox(width: 8),
            Expanded(child: FormText(label: 'Buying rate', initial: _figure(p.buyingRate), keyboard: const TextInputType.numberWithOptions(decimal: true),
                onChanged: (v) => p.buyingRate = parseAmount(v))),
          ]),
          const SizedBox(height: 16),
          FilledButton(onPressed: _busy ? null : _save, child: const Text('Save')),
        ],
      ),
    );
  }
}

/// A stored figure as it is typed: blank for 0, no trailing .0.
String _figure(double v) => v == 0 ? '' : v == v.truncateToDouble() ? v.toInt().toString() : '$v';
