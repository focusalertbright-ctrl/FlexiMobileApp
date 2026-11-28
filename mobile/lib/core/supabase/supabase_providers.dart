import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:supabase_flutter/supabase_flutter.dart';

/// The one Supabase client (initialised in main). Overridden in tests.
final supabaseClientProvider = Provider<SupabaseClient>((ref) => Supabase.instance.client);
