import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';

import '../../../core/errors/error_message.dart';
import '../domain/master_models.dart';

/// Searches a master as the user types (debounced); null query = the first page.
typedef MasterSearch = Future<List<MasterOption>> Function(String query);

/// Opens a master's form for a new record; returns the saved record, or null when the user backs out.
typedef MasterCreate = Future<MasterOption?> Function(BuildContext context);

/// Full-screen search for a master record, built for fast keyboard entry: the box has focus at once, results follow
/// the typing, Up / Down move the highlight, Enter picks it (the only result, or the first), Esc closes. Touch works
/// as a normal list. With [create], a "New ..." row on top ([createLabel], else "New <title>") opens the master's form
/// and picks what it saves. Returns
/// the chosen option, or null.
Future<MasterOption?> showMasterSearch(BuildContext context,
        {required String title, required MasterSearch search, MasterCreate? create, String? createLabel}) =>
    Navigator.of(context).push<MasterOption>(
        MaterialPageRoute(fullscreenDialog: true, builder: (_) => MasterSearchScreen(title: title, search: search, create: create, createLabel: createLabel)));

class MasterSearchScreen extends StatefulWidget {
  const MasterSearchScreen(
      {super.key, required this.title, required this.search, this.create, this.createLabel, this.debounce = const Duration(milliseconds: 250)});

  final String title;
  final MasterSearch search;
  final MasterCreate? create;
  final String? createLabel;
  final Duration debounce;

  @override
  State<MasterSearchScreen> createState() => _MasterSearchScreenState();
}

class _MasterSearchScreenState extends State<MasterSearchScreen> {
  final _query = TextEditingController();
  Timer? _timer;
  List<MasterOption> _results = const [];
  int _highlight = 0;
  bool _loading = false;
  String? _error;
  int _generation = 0;

  @override
  void initState() {
    super.initState();
    _run('');
  }

  @override
  void dispose() {
    _timer?.cancel();
    _query.dispose();
    super.dispose();
  }

  void _changed(String text) {
    _timer?.cancel();
    _timer = Timer(widget.debounce, () => _run(text));
  }

  Future<void> _run(String text) async {
    final generation = ++_generation;
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final results = await widget.search(text.trim());
      // A slower answer to an older query must not replace the newer one.
      if (!mounted || generation != _generation) return;
      setState(() {
        _results = results;
        _highlight = 0;
        _loading = false;
      });
    } catch (e) {
      if (!mounted || generation != _generation) return;
      setState(() {
        _error = errorMessage(e);
        _loading = false;
      });
    }
  }

  void _move(int by) {
    if (_results.isEmpty) return;
    setState(() => _highlight = (_highlight + by).clamp(0, _results.length - 1));
  }

  void _pick([int? index]) {
    final i = index ?? _highlight;
    if (i >= 0 && i < _results.length) Navigator.of(context).pop(_results[i]);
  }

  /// The master's form for a new record; what it saves is picked.
  Future<void> _create() async {
    final made = await widget.create!(context);
    if (made != null && mounted) Navigator.of(context).pop(made);
  }

  @override
  Widget build(BuildContext context) {
    return CallbackShortcuts(
      bindings: {
        const SingleActivator(LogicalKeyboardKey.arrowDown): () => _move(1),
        const SingleActivator(LogicalKeyboardKey.arrowUp): () => _move(-1),
        const SingleActivator(LogicalKeyboardKey.escape): () => Navigator.of(context).pop(),
      },
      child: Scaffold(
        appBar: AppBar(
          title: TextField(
            key: const Key('masterSearchQuery'),
            controller: _query,
            autofocus: true,
            textInputAction: TextInputAction.search,
            decoration: InputDecoration(hintText: 'Search ${widget.title}', border: InputBorder.none),
            onChanged: _changed,
            onSubmitted: (_) => _pick(),
          ),
          bottom: _loading ? const PreferredSize(preferredSize: Size.fromHeight(2), child: LinearProgressIndicator(minHeight: 2)) : null,
        ),
        body: Column(
          children: [
            if (widget.create != null) ...[
              ListTile(
                key: const Key('masterSearchCreate'),
                leading: const Icon(Icons.add),
                title: Text(widget.createLabel ?? 'New ${widget.title.toLowerCase()}'),
                textColor: Theme.of(context).colorScheme.primary,
                iconColor: Theme.of(context).colorScheme.primary,
                onTap: _create,
              ),
              const Divider(height: 1),
            ],
            Expanded(
              child: _error != null
                  ? Center(child: Text(_error!))
                  : _results.isEmpty && !_loading
                      ? const Center(child: Text('Nothing found'))
                      : ListView.builder(
                          itemCount: _results.length,
                          itemBuilder: (context, i) {
                            final o = _results[i];
                            return ListTile(
                              selected: i == _highlight,
                              title: Text(o.name),
                              subtitle: o.detail.isEmpty ? null : Text(o.detail),
                              trailing: o.code.isEmpty ? null : Text(o.code),
                              onTap: () => _pick(i),
                            );
                          },
                        ),
            ),
          ],
        ),
      ),
    );
  }
}

/// A form field showing the chosen master record; tapping it (or Enter / Space when focused) opens the search.
class MasterField extends StatelessWidget {
  const MasterField({
    super.key,
    required this.label,
    required this.value,
    required this.search,
    required this.onChanged,
    this.errorText,
    this.enabled = true,
    this.clearable = false,
    this.create,
    this.createLabel,
  });

  final String label;
  final MasterOption? value;
  final MasterSearch search;
  final ValueChanged<MasterOption?> onChanged;
  final String? errorText;
  final bool enabled;
  final bool clearable;

  /// A shortcut to the master's form from the search ("New ...").
  final MasterCreate? create;
  final String? createLabel;

  Future<void> _open(BuildContext context) async {
    final picked = await showMasterSearch(context, title: label, search: search, create: create, createLabel: createLabel);
    if (picked != null) onChanged(picked);
  }

  @override
  Widget build(BuildContext context) {
    return InkWell(
      onTap: enabled ? () => _open(context) : null,
      child: InputDecorator(
        decoration: InputDecoration(
          labelText: label,
          errorText: errorText,
          enabled: enabled,
          border: const OutlineInputBorder(),
          suffixIcon: clearable && value != null && enabled
              ? IconButton(tooltip: 'Clear', icon: const Icon(Icons.clear), onPressed: () => onChanged(null))
              : const Icon(Icons.search),
        ),
        isEmpty: value == null,
        child: Text(value?.name ?? '', maxLines: 1, overflow: TextOverflow.ellipsis),
      ),
    );
  }
}
