/// Where the next page starts: the sort key and id of the last row read (keyset pagination: the server returns the
/// rows after it, so a page costs the same however deep the list, and rows added meanwhile neither repeat nor skip).
class PageCursor {
  const PageCursor(this.key, this.id);

  final String key;
  final int id;

  @override
  bool operator ==(Object other) => other is PageCursor && other.key == key && other.id == id;

  @override
  int get hashCode => Object.hash(key, id);

  @override
  String toString() => 'PageCursor($key, $id)';
}

/// One batch of a list and where the next one starts; [next] null: the list ends here.
class ItemPage<T> {
  const ItemPage(this.items, this.next);

  final List<T> items;
  final PageCursor? next;

  bool get isLast => next == null;
}

/// Rows a page asks for: about two screens of a list, small enough to arrive quickly on a slow connection.
const pageSize = 40;

/// The longest a page may take before the list offers to try again: well inside the network client's own limit (25 s)
/// and above the database's (8 s) plus a slow round trip.
const pageTimeout = Duration(seconds: 15);

/// The [rows] of a page asked with one row more than [size]: that extra row only says another page follows; the cursor
/// is the last row kept.
ItemPage<T> pageOf<T>(List<T> rows, int size, PageCursor Function(T last) cursor) =>
    rows.length > size ? ItemPage(rows.sublist(0, size), cursor(rows[size - 1])) : ItemPage(rows, null);
