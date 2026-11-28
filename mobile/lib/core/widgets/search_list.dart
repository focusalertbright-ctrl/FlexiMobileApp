import 'dart:async';

import 'package:flutter/material.dart';

import '../errors/error_message.dart';

/// A list that follows a search box (debounced) and reloads on pull-down or when [reload] is bumped.
class SearchList<T> extends StatefulWidget {
  const SearchList({super.key, required this.load, required this.itemBuilder, this.hint = 'Search', this.reload = 0, this.empty = 'Nothing yet'});

  final Future<List<T>> Function(String query) load;
  final Widget Function(BuildContext context, T item) itemBuilder;
  final String hint;
  final String empty;

  /// Change it to reload (after a save or delete).
  final int reload;

  @override
  State<SearchList<T>> createState() => _SearchListState<T>();
}

class _SearchListState<T> extends State<SearchList<T>> {
  final _query = TextEditingController();
  Timer? _timer;
  late Future<List<T>> _future = widget.load('');

  @override
  void didUpdateWidget(SearchList<T> old) {
    super.didUpdateWidget(old);
    if (old.reload != widget.reload) _refresh();
  }

  @override
  void dispose() {
    _timer?.cancel();
    _query.dispose();
    super.dispose();
  }

  void _refresh() => setState(() => _future = widget.load(_query.text.trim()));

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Padding(
          padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
          child: TextField(
            controller: _query,
            decoration: InputDecoration(prefixIcon: const Icon(Icons.search), hintText: widget.hint, border: const OutlineInputBorder(), isDense: true),
            textInputAction: TextInputAction.search,
            onChanged: (_) {
              _timer?.cancel();
              _timer = Timer(const Duration(milliseconds: 300), _refresh);
            },
            onSubmitted: (_) => _refresh(),
          ),
        ),
        Expanded(
          child: RefreshIndicator(
            onRefresh: () async {
              _refresh();
              await _future.catchError((_) => <T>[]);
            },
            child: FutureBuilder<List<T>>(
              future: _future,
              builder: (context, snap) {
                if (snap.connectionState != ConnectionState.done) return const Center(child: CircularProgressIndicator());
                if (snap.hasError) return ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Text(errorMessage(snap.error!)))]);
                final items = snap.data ?? const [];
                if (items.isEmpty) return ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Center(child: Text(widget.empty)))]);
                return ListView.separated(
                  itemCount: items.length,
                  separatorBuilder: (_, _) => const Divider(height: 1),
                  itemBuilder: (context, i) => widget.itemBuilder(context, items[i]),
                );
              },
            ),
          ),
        ),
      ],
    );
  }
}

/// A text box bound to a value: its error from the server shown under it.
class FormText extends StatelessWidget {
  const FormText({
    super.key,
    required this.label,
    required this.initial,
    required this.onChanged,
    this.error,
    this.keyboard,
    this.capitalization = TextCapitalization.none,
    this.maxLines = 1,
    this.maxLength,
    this.fieldKey,
    this.enabled = true,
  });

  final String label;
  final String initial;
  final ValueChanged<String> onChanged;
  final String? error;
  final TextInputType? keyboard;
  final TextCapitalization capitalization;
  final int maxLines;

  /// At most this many characters can be typed (a counter shows below the box).
  final int? maxLength;
  final Key? fieldKey;
  final bool enabled;

  @override
  Widget build(BuildContext context) => TextFormField(
        key: fieldKey,
        initialValue: initial,
        decoration: InputDecoration(labelText: label, errorText: error, border: const OutlineInputBorder()),
        keyboardType: keyboard,
        textCapitalization: capitalization,
        textInputAction: maxLines == 1 ? TextInputAction.next : TextInputAction.newline,
        maxLines: maxLines,
        maxLength: maxLength,
        enabled: enabled,
        onChanged: onChanged,
      );
}

/// A number box (empty = 0).
double parseAmount(String text) => double.tryParse(text.replaceAll(',', '').trim()) ?? 0;

String amountText(double v) => v == 0 ? '' : (v == v.roundToDouble() ? v.toStringAsFixed(0) : v.toString());
