import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/errors/error_message.dart';
import '../../../core/format.dart';
import '../../../core/l10n/app_language.dart';
import '../../../core/widgets/list_row.dart';
import '../../../core/widgets/paged_list.dart';
import '../../../core/widgets/single_flight.dart';
import '../../company/application/company_providers.dart';
import '../../security/rights.dart';
import '../../subscription/subscription.dart';
import '../../subscription/subscription_screens.dart';
import '../application/voucher_providers.dart';
import '../data/voucher_repository.dart';
import '../domain/voucher_types.dart';
import '../../mail/voucher_mail.dart';
import 'voucher_actions.dart';
import 'voucher_form_screen.dart';


/// The register of one voucher type: newest first, searched by number or party; each voucher prints and deletes.
class VoucherListScreen extends ConsumerStatefulWidget {
  const VoucherListScreen({super.key, required this.type});

  final VoucherType type;

  @override
  ConsumerState<VoucherListScreen> createState() => _VoucherListScreenState();
}

class _VoucherListScreenState extends ConsumerState<VoucherListScreen> with SingleFlight {
  int _reload = 0;

  /// One voucher opens at a time: a double tap on a row (or New) pushes one form.
  Future<void> _open(int id) => singleFlight('open', () async {
        if (id == 0 && !await ensureCanEnter(context)) return;
        if (!mounted) return;
        final changed = await Navigator.of(context).push<bool>(MaterialPageRoute(builder: (_) => VoucherFormScreen(type: widget.type, id: id)));
        if (!mounted) return;
        if (changed == true) setState(() => _reload++);
        ref.invalidate(subscriptionProvider);
      });

  @override
  Widget build(BuildContext context) {
    final repo = ref.watch(voucherRepositoryProvider);
    // The role's rights on this voucher type: New, Print and Delete show only when allowed (the server checks too).
    final access = accessOf(ref);
    final item = voucherRight(widget.type);
    final canPrint = access.can(item, 'print'), canDelete = access.can(item, 'delete');
    // Only the working financial year's vouchers, as the web's registers.
    final years = ref.watch(workingYearProvider);
    final year = years.value?.current;
    if (year == null) {
      return Scaffold(
        appBar: AppBar(title: Text(context.tr(widget.type.title))),
        body: Center(
          child: years.hasError
              ? Padding(
                  padding: const EdgeInsets.all(32),
                  child: Column(mainAxisSize: MainAxisSize.min, children: [
                    Text(errorMessage(years.error!), textAlign: TextAlign.center),
                    const SizedBox(height: 16),
                    FilledButton(onPressed: () => ref.invalidate(workingYearProvider), child: const Text('Try again')),
                  ]),
                )
              : years.isLoading
                  ? const CircularProgressIndicator()
                  : const Padding(padding: EdgeInsets.all(32), child: Text('No financial year is set for this company.', textAlign: TextAlign.center)),
        ),
      );
    }
    return Scaffold(
      appBar: AppBar(title: Text(context.tr(widget.type.title)), actions: [
        Padding(padding: const EdgeInsets.only(right: 16), child: Center(child: Text('FY ${year.label}', key: const Key('listYear')))),
      ]),
      // A page at a time, the newest first: a busy year's thousands of vouchers scroll as smoothly as a few. A new year
      // (the key) starts a fresh list, so an answer for the old year can never land in it.
      body: PagedSearchList<VoucherListItem>(
        key: ValueKey(year.id),
        hint: 'Number or party',
        bottomPadding: 88, // clear of the New button
        reload: _reload,
        empty: 'No ${widget.type.title.toLowerCase()} in FY ${year.label}',
        load: (q, after) => repo.page(widget.type, yearId: year.id, query: q, after: after),
        itemBuilder: (context, v) => ListRow(
          key: Key('voucher-${v.id}'),
          title: v.party.isEmpty ? v.number : v.party,
          subtitle: '${v.number} · ${day(v.date)}${v.status == 1 ? ' · Suspended' : v.status == 3 ? ' · Imported' : ''}',
          trailing: Row(mainAxisSize: MainAxisSize.min, children: [
            if (v.mail != 0)
              Padding(
                padding: const EdgeInsets.only(right: 6),
                child: Tooltip(
                  message: v.mail == 1 ? 'Mail sent' : 'Mail not sent',
                  child: Icon(v.mail == 1 ? Icons.mark_email_read_outlined : Icons.schedule_send_outlined,
                      key: Key('voucherMailFlag-${v.id}'), size: 18, color: v.mail == 1 ? Colors.green.shade700 : Colors.orange.shade700),
                ),
              ),
            ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 130),
              child: Text(money(v.net), maxLines: 1, overflow: TextOverflow.ellipsis, style: Theme.of(context).textTheme.titleSmall),
            ),
            if (canPrint || canDelete)
              RowMenu<String>(
                key: Key('voucherMore-${v.id}'),
                onSelected: (action) async {
                  if (action == 'print') return printVoucher(context, ref, widget.type, v.id);
                  if (action == 'share') return shareVoucher(context, ref, widget.type, v.id);
                  if (action == 'mail') {
                    await mailVoucher(context, ref, widget.type, v.id, v.number);
                    if (mounted) setState(() => _reload++);
                    return;
                  }
                  if (await deleteVoucher(context, ref, widget.type, v.id, v.number) && mounted) setState(() => _reload++);
                },
                items: () => [
                  if (canPrint) const PopupMenuItem(value: 'print', child: ListTile(leading: Icon(Icons.print_outlined), title: Text('Print'))),
                  if (canPrint) const PopupMenuItem(value: 'share', child: ListTile(leading: Icon(Icons.share_outlined), title: Text('Share PDF'))),
                  if (canPrint && mailVoucherTypes.contains(widget.type))
                    const PopupMenuItem(value: 'mail', child: ListTile(leading: Icon(Icons.forward_to_inbox_outlined), title: Text('Send e-mail'))),
                  if (canDelete) const PopupMenuItem(value: 'delete', child: ListTile(leading: Icon(Icons.delete_outline), title: Text('Delete'))),
                ],
              )
            else
              const SizedBox(width: 8),
          ]),
          onTap: () => _open(v.id),
        ),
      ),
      floatingActionButton: access.can(item, 'add')
          ? FloatingActionButton.extended(onPressed: () => _open(0), icon: const Icon(Icons.add), label: Text('New ${widget.type.title}'))
          : null,
    );
  }
}
