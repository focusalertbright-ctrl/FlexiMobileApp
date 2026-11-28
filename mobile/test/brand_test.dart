import 'dart:io';

import 'package:flutter_test/flutter_test.dart';
import 'package:manishee/app/brand.dart';
import 'package:manishee/core/format.dart';

void main() {
  final version = File('pubspec.yaml').readAsLinesSync().firstWhere((l) => l.startsWith('version:')).substring('version:'.length).trim();

  test('appVersion is pubspec.yaml\'s version (without the build number)', () {
    expect(appVersion, version.split('+').first);
  });

  test('appBuild is pubspec.yaml\'s build number', () {
    expect(appBuild, int.parse(version.split('+').last));
  });

  test('the update date is a real day, not after today', () {
    final updated = DateTime.parse(appUpdatedOn);
    expect(appUpdatedOn, matches(RegExp(r'^\d{4}-\d{2}-\d{2}$')));
    expect(updated.isAfter(DateTime.now()), isFalse);
    expect(appVersionLine(day), 'Version $appVersion ($appBuild) · Updated ${day(updated)}');
  });
}
