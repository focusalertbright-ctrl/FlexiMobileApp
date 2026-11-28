import 'dart:async';

import 'package:flutter/material.dart';

import '../errors/error_message.dart';
import '../network/network.dart';
import '../paging.dart';

/// A long list behind a search box, read a page at a time as it is scrolled (Products, Accounts).
///
/// Smooth at 60 / 120 frames a second however long the list: rows are built only as they come on screen, all of one
/// height ([itemExtent]: no measuring while scrolling), and the next page is asked for while [preloadExtent] of rows
/// are still below the screen, so scrolling rarely meets the end. One page is read at a time; an answer to an older
/// search or reload is dropped. A page that fails or takes longer than [timeout] ends the list with a message and Try
/// again, never an endless spinner.
class PagedSearchList<T> extends StatefulWidget {
  const PagedSearchList({
    super.key,
    required this.load,
    required this.itemBuilder,
    this.hint = 'Search',
    this.empty = 'Nothing yet',
    this.reload = 0,
    this.itemExtent = 72,
    this.preloadExtent = 1200,
    this.timeout = pageTimeout,
    this.bottomPadding = 0,
  });

  /// The page after [after] (null: the first) of the rows matching [query].
  final Future<ItemPage<T>> Function(String query, PageCursor? after) load;
  final Widget Function(BuildContext context, T item) itemBuilder;
  final String hint, empty;

  /// Change it to read the list again (after a save or delete).
  final int reload;

  /// Every row's height, the footer's too.
  final double itemExtent;

  /// How far below the screen the next page is asked for (pixels).
  final double preloadExtent;

  /// The longest a page may take.
  final Duration timeout;

  /// Room below the last row (the footer): under a floating button, 88 keeps the end and Try again tappable.
  final double bottomPadding;

  @override
  State<PagedSearchList<T>> createState() => _PagedSearchListState<T>();
}

class _PagedSearchListState<T> extends State<PagedSearchList<T>> {
  final _query = TextEditingController();
  final _scroll = ScrollController();
  Timer? _debounce;

  final _items = <T>[];
  PageCursor? _next;
  bool _done = false, _loading = false;
  Object? _error;

  /// Bumped by every new search or reload: a page answering an older one is dropped.
  int _generation = 0;

  @override
  void initState() {
    super.initState();
    _scroll.addListener(_onScroll);
    _restart();
  }

  @override
  void didUpdateWidget(PagedSearchList<T> old) {
    super.didUpdateWidget(old);
    if (old.reload != widget.reload) _restart();
  }

  @override
  void dispose() {
    _debounce?.cancel();
    _scroll.dispose();
    _query.dispose();
    super.dispose();
  }

  /// From the first page again (a new search, a reload, pull-down).
  Future<void> _restart() {
    _generation++;
    _items.clear();
    _next = null;
    _done = false;
    _loading = false;
    _error = null;
    if (_scroll.hasClients) _scroll.jumpTo(0);
    if (mounted) setState(() {});
    return _loadMore();
  }

  void _onScroll() {
    if (_scroll.position.extentAfter < widget.preloadExtent) _loadMore();
  }

  Future<void> _loadMore() async {
    if (_loading || _done || _error != null) return;
    final generation = _generation;
    setState(() => _loading = true);
    try {
      final page = await widget
          .load(_query.text.trim(), _next)
          .timeout(widget.timeout, onTimeout: () => throw const SlowNetworkException());
      if (!mounted || generation != _generation) return;
      setState(() {
        _items.addAll(page.items);
        _next = page.next;
        _done = page.isLast;
      });
    } catch (e) {
      if (mounted && generation == _generation) setState(() => _error = e);
    } finally {
      if (mounted && generation == _generation) {
        setState(() => _loading = false);
        // A first page shorter than the screen gives nothing to scroll: read on until the screen is full.
        WidgetsBinding.instance.addPostFrameCallback((_) {
          if (mounted && generation == _generation && _scroll.hasClients && _scroll.position.extentAfter < widget.preloadExtent) _loadMore();
        });
      }
    }
  }

  void _retry() {
    setState(() => _error = null);
    _loadMore();
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Column(children: [
      Padding(
        padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
        child: TextField(
          key: const Key('pagedSearch'),
          controller: _query,
          decoration: InputDecoration(prefixIcon: const Icon(Icons.search), hintText: widget.hint, border: const OutlineInputBorder(), isDense: true),
          textInputAction: TextInputAction.search,
          onChanged: (_) {
            _debounce?.cancel();
            _debounce = Timer(const Duration(milliseconds: 300), _restart);
          },
          onSubmitted: (_) {
            _debounce?.cancel();
            _restart();
          },
        ),
      ),
      Expanded(
        child: RefreshIndicator(
          onRefresh: _restart,
          child: _items.isEmpty && (_loading || (_error == null && !_done))
              ? const Center(child: CircularProgressIndicator())
              : _items.isEmpty && _error != null
                  ? ListView(children: [_Failed(error: _error!, onRetry: _retry, padding: const EdgeInsets.all(32))])
                  : _items.isEmpty
                      ? ListView(children: [Padding(padding: const EdgeInsets.all(32), child: Center(child: Text(widget.empty)))])
                      : ListView.builder(
                          key: const Key('pagedList'),
                          controller: _scroll,
                          physics: const AlwaysScrollableScrollPhysics(),
                          keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.onDrag,
                          itemExtent: widget.itemExtent,
                          // The rows hold nothing to keep while off screen: no keep-alive wrapper for each.
                          addAutomaticKeepAlives: false,
                          // Nor a layer each: the rows never repaint on their own, and fewer layers are quicker to draw.
                          addRepaintBoundaries: false,
                          padding: EdgeInsets.only(bottom: widget.bottomPadding),
                          // The rows, then one footer: loading, failed (Try again) or the end.
                          itemCount: _items.length + 1,
                          itemBuilder: (context, i) {
                            if (i < _items.length) {
                              return DecoratedBox(
                                decoration: BoxDecoration(border: Border(bottom: BorderSide(color: theme.dividerColor, width: .5))),
                                child: widget.itemBuilder(context, _items[i]),
                              );
                            }
                            if (_error != null) return _Failed(key: const Key('pageFailed'), error: _error!, onRetry: _retry);
                            if (!_done) return const Center(key: Key('pageLoading'), child: SizedBox.square(dimension: 24, child: CircularProgressIndicator(strokeWidth: 2)));
                            return Center(
                              key: const Key('pageEnd'),
                              child: Text('${_items.length} in all', style: theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)),
                            );
                          },
                        ),
        ),
      ),
    ]);
  }
}

/// Why a page did not come, and Try again.
class _Failed extends StatelessWidget {
  const _Failed({super.key, required this.error, required this.onRetry, this.padding = EdgeInsets.zero});

  final Object error;
  final VoidCallback onRetry;
  final EdgeInsets padding;

  @override
  Widget build(BuildContext context) => Padding(
        padding: padding,
        child: Row(mainAxisAlignment: MainAxisAlignment.center, children: [
          Flexible(child: Text(errorMessage(error), maxLines: 2, overflow: TextOverflow.ellipsis, textAlign: TextAlign.center)),
          TextButton(key: const Key('pageRetry'), onPressed: onRetry, child: const Text('Try again')),
        ]),
      );
}
