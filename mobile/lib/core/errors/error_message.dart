import 'package:flutter/foundation.dart';
import 'package:flutter/scheduler.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

import '../network/network.dart';
import '../supabase/company_scoped_db.dart';

/// A write the server refused for the subscription: MNRO1 (read-only, the trial or plan is over) or MNQ01 (the
/// month's transaction limit).
class SubscriptionRefusal {
  SubscriptionRefusal(this.code, this.message);

  final String code, message;

  bool get limitReached => code == 'MNQ01';
}

/// The last refusal; the home shell listens and offers the plans (whichever screen the save came from).
final subscriptionRefusals = ValueNotifier<SubscriptionRefusal?>(null);

bool isSubscriptionRefusal(Object error) => error is PostgrestException && (error.code == 'MNRO1' || error.code == 'MNQ01');

String _refused(PostgrestException e) {
  // After the frame: errorMessage is also called while building.
  SchedulerBinding.instance.addPostFrameCallback((_) => subscriptionRefusals.value = SubscriptionRefusal(e.code!, e.message));
  return e.message;
}

/// The text to show the user for an error from Supabase or the app. No internet and a slow one say so (also when
/// Supabase's sign-in wraps them, as AuthRetryableFetchException with the cause in its message).
/// The database gave up on a statement (8 s for a signed-in user) or on waiting for a lock.
const serverBusyText = 'The server took too long to answer. Please try again in a moment.';

/// Data the app could not read (a field missing or malformed).
const unreadableText = 'Some data could not be read. Please try again; if it keeps happening, tell support.';

String errorMessage(Object error) => switch (error) {
      _ when isSlowNetwork(error) || '$error'.contains('too slow') => slowInternetText,
      _ when isNoInternet(error) => noInternetText,
      AuthRetryableFetchException e when e.statusCode == null => noInternetText,
      AuthRetryableFetchException _ => 'The server is not answering. Please try again in a moment.',
      AuthException e => e.message,
      PostgrestException e when isSubscriptionRefusal(e) => _refused(e),
      PostgrestException e when e.code == '57014' || e.code == '55P03' => serverBusyText,
      // A role without a right says which (the server's own words); any other refusal is another company's data.
      PostgrestException e when e.code == '42501' && e.message.startsWith("You don't have rights") => e.message,
      PostgrestException e when e.code == '42501' => 'You do not have access to this company.',
      PostgrestException e => e.message,
      CompanyMismatchException _ => 'This record belongs to another company.',
      FormatException _ => unreadableText,
      _ => 'Something went wrong. Check the connection and try again.',
    };
