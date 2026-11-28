/// The product's name wherever the user sees it (the phone shows it from AndroidManifest.xml / Info.plist).
const appName = 'Flexi-Billing Lite';

/// The app's version (pubspec.yaml's, without the build number; a test keeps them alike): sent with a plan payment.
const appVersion = '1.0.0';

/// pubspec.yaml's build number (after the '+'; a test keeps them alike).
const appBuild = 5;

/// The day this build was last updated (yyyy-MM-dd), shown in More beside the version. Set it with each new build.
const appUpdatedOn = '2026-11-28';

/// "Version 1.0.0 (3) · Updated 11 Nov 2026", [day] formatting the date.
String appVersionLine(String Function(DateTime) day) => 'Version $appVersion ($appBuild) · Updated ${day(DateTime.parse(appUpdatedOn))}';
