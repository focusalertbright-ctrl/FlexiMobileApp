import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/theme.dart';
import '../../../core/errors/error_message.dart';
import '../../auth/application/auth_providers.dart';
import '../application/company_providers.dart';
import 'company_details_fields.dart';
import 'company_logo_card.dart';

/// Company details: the desktop's Edit Company trimmed to what a company needs to bill (name, contact, address, state,
/// GSTIN, PAN) and its logo (saved at once, shown beside the name and printed on bills); its code, financial year,
/// taxpayer type, turnover and the rest keep their values.
///
/// [firstTime]: the owner's first sign-in after signing up with the company name only. The app opens once it is saved.
class CompanyDetailsScreen extends ConsumerStatefulWidget {
  const CompanyDetailsScreen({super.key, this.firstTime = false});

  final bool firstTime;

  @override
  ConsumerState<CompanyDetailsScreen> createState() => _CompanyDetailsScreenState();
}

class _CompanyDetailsScreenState extends ConsumerState<CompanyDetailsScreen> {
  final _form = GlobalKey<FormState>();
  CompanyDetailsInput? _input;
  bool _busy = false;
  String? _message;

  @override
  void dispose() {
    _input?.dispose();
    super.dispose();
  }

  Future<void> _save() async {
    if (_busy) return; // a second tap while it runs
    final input = _input!;
    if (!_form.currentState!.validate()) return;
    setState(() {
      _busy = true;
      _message = null;
    });
    try {
      final details = input.value;
      final r = await ref.read(companyDetailsRepositoryProvider).save(details);
      if (!r.ok) {
        if (mounted) setState(() => _message = r.summary);
        return;
      }
      final renamed = details.name.trim() != ref.read(activeCompanyProvider).name;
      ref.invalidate(companyDetailsProvider);
      // The company's name shows on the home screen and in the company list.
      if (renamed) await ref.read(companyControllerProvider.notifier).refresh();
      if (!widget.firstTime && mounted) {
        final messenger = ScaffoldMessenger.of(context);
        Navigator.of(context).pop();
        messenger.showSnackBar(const SnackBar(content: Text('Company details saved')));
      }
    } catch (e) {
      if (mounted) setState(() => _message = errorMessage(e));
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    // Read once: the form keeps what is typed while the details reload after saving.
    if (_input == null) {
      final loaded = ref.watch(companyDetailsProvider);
      if (loaded.value case final details?) {
        _input = CompanyDetailsInput(details);
      } else {
        return Scaffold(
          appBar: AppBar(title: const Text('Company details')),
          body: Center(
            child: loaded.hasError ? Text(errorMessage(loaded.error!), textAlign: TextAlign.center) : const CircularProgressIndicator(),
          ),
        );
      }
    }
    return Scaffold(
      appBar: AppBar(
        title: const Text('Company details'),
        automaticallyImplyLeading: !widget.firstTime,
        actions: [
          if (widget.firstTime)
            IconButton(tooltip: 'Sign out', icon: const Icon(Icons.logout), onPressed: () => ref.read(authRepositoryProvider).signOut())
          else
            IconButton(tooltip: 'Save', icon: const Icon(Icons.check), onPressed: _busy ? null : _save),
        ],
      ),
      body: SafeArea(
        child: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.fromLTRB(20, 8, 20, 24),
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 480),
              child: Form(
                key: _form,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    if (widget.firstTime) ...[
                      const Center(child: IconBadge(Icons.storefront_outlined, size: 72)),
                      const SizedBox(height: 16),
                      Text(
                        'Welcome! Complete your company details. They are printed on your invoices, and the state decides '
                        'CGST + SGST or IGST.',
                        textAlign: TextAlign.center,
                        style: TextStyle(color: theme.colorScheme.onSurfaceVariant),
                      ),
                      const SizedBox(height: 24),
                    ],
                    if (!widget.firstTime) ...[
                      CompanyLogoCard(enabled: !_busy),
                      const SizedBox(height: 20),
                    ],
                    CompanyDetailsFields(input: _input!, enabled: !_busy, withEmailAndPan: true),
                    if (_message != null) ...[
                      const SizedBox(height: 16),
                      Text(_message!, key: const Key('company-details-message'), style: TextStyle(color: theme.colorScheme.error)),
                    ],
                    const SizedBox(height: 24),
                    FilledButton(
                      key: const Key('save-company-details'),
                      onPressed: _busy ? null : _save,
                      child: _busy
                          ? const SizedBox.square(dimension: 20, child: CircularProgressIndicator(strokeWidth: 2))
                          : Text(widget.firstTime ? 'Save and continue' : 'Save'),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
