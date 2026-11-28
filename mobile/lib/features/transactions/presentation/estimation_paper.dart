import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../../pos/pos_repository.dart';
import '../../../core/settings/company_settings.dart';

/// The paper the company's Estimations print on (saved on the server): a 3, 4 or 5 inch thermal roll, or A4 (the
/// invoice layout, as before).
class EstimationPaperController extends CompanySettingController<PosPaper> {
  @override
  String get key => 'estimationPaper';
  @override
  String get legacyKey => 'print.paper.3201';
  @override
  PosPaper get defaults => PosPaper.a4;

  @override
  PosPaper decode(Object? json) => PosPaper.of('$json');
  @override
  Object? encode(PosPaper value) => value.key;

  @override
  PosPaper? readLegacy(SharedPreferences prefs) {
    final saved = prefs.getString(legacyKey);
    return saved == null ? null : PosPaper.of(saved);
  }

  @override
  Future<void> writeLegacy(SharedPreferences prefs, PosPaper value) => prefs.setString(legacyKey, value.key);
}

final estimationPaperProvider = NotifierProvider<EstimationPaperController, PosPaper>(EstimationPaperController.new);

String paperText(PosPaper p) => p.thermal ? '${p.label} thermal roll' : 'A4 page';

/// More › Settings › Estimation print: choose the paper.
Future<void> showEstimationPaperSheet(BuildContext context) => showModalBottomSheet<void>(
      context: context,
      builder: (context) => SafeArea(
        child: Consumer(builder: (context, ref, _) {
          final current = ref.watch(estimationPaperProvider);
          return RadioGroup<PosPaper>(
            groupValue: current,
            onChanged: (p) {
              if (p == null) return;
              ref.read(estimationPaperProvider.notifier).save(p);
              Navigator.pop(context);
            },
            child: ListView(shrinkWrap: true, padding: const EdgeInsets.fromLTRB(12, 0, 12, 12), children: [
              Padding(
                padding: const EdgeInsets.fromLTRB(12, 0, 12, 4),
                child: Text('Estimation print', style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700)),
              ),
              Padding(
                padding: const EdgeInsets.fromLTRB(12, 0, 12, 8),
                child: Text('The paper Estimations print on from this phone.', style: Theme.of(context).textTheme.bodySmall),
              ),
              for (final p in PosPaper.values) RadioListTile<PosPaper>(key: Key('estimationPaper-${p.key}'), value: p, title: Text(paperText(p))),
            ]),
          );
        }),
      ),
    );
