import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../masters/application/master_providers.dart';
import '../../masters/domain/master_models.dart';
import '../../masters/presentation/account_screens.dart';
import '../../masters/presentation/master_search.dart';
import '../../masters/presentation/product_screens.dart';
import 'report_frame.dart';
import 'report_grid.dart';
import 'report_output.dart';

/// Which master a group-wise list is of.
enum MasterReportKind {
  account('Account List', 'All accounts'),
  product('Product List', 'All products');

  const MasterReportKind(this.title, this.everything);
  final String title, everything;
}

/// The Account List as a table (screen, Excel, PDF): every detail of each account, its group first.
ReportTable accountListTable(List<MasterReportRow> rows) => ReportTable(
      columns: const [
        ReportColumn('Group', flex: 3),
        ReportColumn('Name', flex: 4),
        ReportColumn('Code', flex: 2),
        ReportColumn('Account type', flex: 2),
        ReportColumn('Mobile', flex: 2),
        ReportColumn('E-mail', flex: 3),
        ReportColumn('Address', flex: 4),
        ReportColumn('City', flex: 2),
        ReportColumn('State', flex: 2),
        ReportColumn('Country', flex: 2),
        ReportColumn('PIN'),
        ReportColumn('GSTIN', flex: 3),
        ReportColumn('PAN', flex: 2),
        ReportColumn('Taxpayer', flex: 2),
        ReportColumn('Business type', flex: 2),
        ReportColumn('Credit limit', numeric: true, flex: 2),
        ReportColumn('Credit days', numeric: true, decimals: 0),
        ReportColumn('Payment terms', flex: 2),
        ReportColumn('Status'),
      ],
      rows: [
        for (final r in rows)
          [
            r.group, r.text('name'), r.text('code'), r.text('type'), r.text('mobile'), r.text('email'),
            // An address typed on several lines prints on one.
            r.text('address').replaceAll(RegExp(r'\s*\n\s*'), ', '),
            r.text('city'), r.text('state'), r.text('country'), r.text('pin'), r.text('gstin'), r.text('pan'), r.text('taxpayer'),
            r.text('businessType'), r.number('creditLimit'), r.number('creditDays'), r.text('paymentTerms'), r.active ? 'Active' : 'Inactive',
          ],
      ],
    );

/// The Product List as a table: every detail of each product, its group first.
ReportTable productListTable(List<MasterReportRow> rows) => ReportTable(
      columns: const [
        ReportColumn('Group', flex: 3),
        ReportColumn('Name', flex: 4),
        ReportColumn('Code', flex: 2),
        ReportColumn('Product type', flex: 2),
        ReportColumn('Category', flex: 2),
        ReportColumn('HSN code', flex: 2),
        ReportColumn('Tax', flex: 2),
        ReportColumn('Unit'),
        ReportColumn('Barcode', flex: 2),
        ReportColumn('Selling rate', numeric: true, flex: 2),
        ReportColumn('Buying rate', numeric: true, flex: 2),
        ReportColumn('Status'),
      ],
      rows: [
        for (final r in rows)
          [
            r.group, r.text('name'), r.text('code'), r.text('type'), r.text('category'), r.text('hsn'), r.text('tax'), r.text('unit'),
            r.text('barcode'), r.number('sellingRate'), r.number('buyingRate'), r.active ? 'Active' : 'Inactive',
          ],
      ],
    );

/// Reports › Masters: every account (or product) under the chosen group and the groups below it, with all its
/// details (address, mobile, GSTIN, ... / HSN, tax, unit, rates); no group: all of them. Tap a row to open it.
class MasterReportScreen extends ConsumerStatefulWidget {
  const MasterReportScreen({super.key, required this.kind});

  final MasterReportKind kind;

  @override
  ConsumerState<MasterReportScreen> createState() => _MasterReportScreenState();
}

class _MasterReportScreenState extends ConsumerState<MasterReportScreen> {
  MasterOption? _group;
  bool _inactive = true;

  bool get _accounts => widget.kind == MasterReportKind.account;

  List<MasterReportRow> _shown(List<MasterReportRow> all) => _inactive ? all : [for (final r in all) if (r.active) r];

  ReportTable _table(List<MasterReportRow> all) => _accounts ? accountListTable(_shown(all)) : productListTable(_shown(all));

  @override
  Widget build(BuildContext context) {
    final customers = ref.watch(customerRepositoryProvider);
    final products = ref.watch(productRepositoryProvider);
    return ReportFrame<List<MasterReportRow>>(
      title: widget.kind.title,
      noPeriod: true,
      filterKey: _group?.id,
      load: (_) => _accounts ? customers.groupReport(_group?.id ?? 0) : products.groupReport(_group?.id ?? 0),
      filterText: [_group == null ? widget.kind.everything : 'Group: ${_group!.name}', if (!_inactive) 'Active only'].join(' · '),
      table: _table,
      chart: (all) => ReportChart.top('${_accounts ? 'Accounts' : 'Products'} by group', [for (final r in _shown(all)) (r.group, 1.0)]),
      filters: Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
        MasterField(
          key: const Key('masterReportGroup'),
          label: 'Group (blank: all)',
          value: _group,
          clearable: true,
          search: _accounts ? customers.groupList : products.groupList,
          onChanged: (v) => setState(() => _group = v),
        ),
        SwitchListTile(
          key: const Key('masterReportInactive'),
          contentPadding: EdgeInsets.zero,
          dense: true,
          title: const Text('Show inactive too'),
          value: _inactive,
          onChanged: (v) => setState(() => _inactive = v),
        ),
      ]),
      builder: (context, all) {
        final rows = _shown(all);
        if (rows.isEmpty) return emptyReport(_group == null ? 'Nothing in the master yet' : 'Nothing under ${_group!.name}');
        final groups = {for (final r in rows) r.group}.length;
        return Column(crossAxisAlignment: CrossAxisAlignment.stretch, children: [
          SummaryTiles([
            (_accounts ? 'Accounts' : 'Products', '${rows.length}'),
            ('Groups', '$groups'),
            ('Inactive', '${rows.where((r) => !r.active).length}'),
          ]),
          Expanded(
            child: ReportGrid(
              table: _table(all),
              hint: 'Tap a row to open it',
              onTap: (i) => Navigator.of(context).push(MaterialPageRoute(
                builder: (_) => _accounts ? AccountFormScreen(id: (rows[i].values['id'] as num).toInt()) : ProductFormScreen(id: (rows[i].values['id'] as num).toInt()),
              )),
            ),
          ),
        ]);
      },
    );
  }
}
