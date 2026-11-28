import 'package:flutter/material.dart';

/// A row of a long list (Entries, Products, Accounts): a title, a line under it and something at the end, as light as
/// a tappable row can be. ListTile builds a great deal per row (its own layout, theme merges, icon themes); in a list
/// scrolled at speed every new row on screen is built within the frame, so the rows are kept to a Row of two Texts.
class ListRow extends StatelessWidget {
  const ListRow({super.key, required this.title, this.subtitle = '', this.trailing, this.onTap});

  final String title, subtitle;
  final Widget? trailing;
  final VoidCallback? onTap;

  @override
  Widget build(BuildContext context) {
    final text = Theme.of(context).textTheme;
    return InkWell(
      onTap: onTap,
      child: Padding(
        padding: const EdgeInsets.only(left: 16, right: 8),
        child: Row(children: [
          Expanded(
            child: Column(mainAxisAlignment: MainAxisAlignment.center, crossAxisAlignment: CrossAxisAlignment.start, children: [
              Text(title, maxLines: 1, overflow: TextOverflow.ellipsis, style: text.bodyLarge),
              if (subtitle.isNotEmpty) Text(subtitle, maxLines: 1, overflow: TextOverflow.ellipsis, style: text.bodyMedium?.copyWith(color: Theme.of(context).colorScheme.onSurfaceVariant)),
            ]),
          ),
          ?trailing,
        ]),
      ),
    );
  }
}

/// A row's "more" (⋮): the menu opens where it is tapped. A bare icon, not a PopupMenuButton, which builds an icon
/// button, a tooltip and the menu's state for every row on screen.
class RowMenu<T> extends StatelessWidget {
  const RowMenu({super.key, required this.items, required this.onSelected, this.label = 'More'});

  final List<PopupMenuEntry<T>> Function() items;
  final ValueChanged<T> onSelected;
  final String label;

  @override
  Widget build(BuildContext context) {
    var at = Offset.zero;
    return Semantics(
      button: true,
      label: label,
      child: InkResponse(
        radius: 22,
        onTapDown: (d) => at = d.globalPosition,
        onTap: () async {
          final overlay = Overlay.of(context).context.findRenderObject()! as RenderBox;
          final picked = await showMenu<T>(
            context: context,
            position: RelativeRect.fromRect(at & const Size(1, 1), Offset.zero & overlay.size),
            items: items(),
          );
          if (picked != null) onSelected(picked);
        },
        child: const Padding(padding: EdgeInsets.all(10), child: Icon(Icons.more_vert, size: 22)),
      ),
    );
  }
}
