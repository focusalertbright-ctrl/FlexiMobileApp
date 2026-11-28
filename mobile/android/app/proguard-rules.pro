# shared_preferences_android calls its Kotlin API from Dart over JNI, looking methods up by name and signature.
# R8 must leave those classes, and the Kotlin coroutine types in their signatures, unrenamed.
-keep class io.flutter.plugins.sharedpreferences.** { *; }
-keep class kotlin.coroutines.** { *; }
-keep class kotlin.Result** { *; }

# Flutter's embedding and plugins are reached by name from the engine; keep them.
-keep class io.flutter.** { *; }
-keep class io.flutter.plugins.** { *; }
-dontwarn io.flutter.embedding.**
# Play Core (deferred components) is referenced by the Flutter embedding but not used by this app.
-dontwarn com.google.android.play.core.**
# Rename everything else into short meaningless names, and drop source file names / line numbers from stack traces.
-repackageclasses ''
-renamesourcefileattribute SourceFile
