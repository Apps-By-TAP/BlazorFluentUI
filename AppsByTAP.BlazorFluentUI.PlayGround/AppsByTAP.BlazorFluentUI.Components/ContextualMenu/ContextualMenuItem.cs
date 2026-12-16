using AppsByTAP.BlazorFluentUI.Components.Icon;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.ContextualMenu
{
    /// <summary>
    /// One entry of a <see cref="ContextualMenu"/>: a command, a link, a checkable item, a submenu, a divider or a header.
    /// </summary>
    public class ContextualMenuItem
    {
        /// <summary>Optional identifier for your own use, for example in OnItemClick.</summary>
        public string Key { get; set; }

        public string Text { get; set; }

        /// <summary>Text shown at the right of the item, such as a keyboard shortcut. It is not a working shortcut.</summary>
        public string SecondaryText { get; set; }

        public IconTypes Icon { get; set; } = IconTypes.None;

        /// <summary>In a CommandBar, shows only the icon; Text becomes the button's accessible name and tooltip. Menus ignore it.</summary>
        public bool IconOnly { get; set; }

        public ContextualMenuItemType ItemType { get; set; } = ContextualMenuItemType.Normal;

        public bool Disabled { get; set; }

        /// <summary>Makes the item a check item. Choosing it flips <see cref="IsChecked"/>.</summary>
        public bool CanCheck { get; set; }

        /// <summary>Whether a check item shows its check mark. The menu updates it when the item is chosen.</summary>
        public bool IsChecked { get; set; }

        /// <summary>Renders the item as a link. The menu closes and the browser follows it.</summary>
        public string Href { get; set; }

        /// <summary>The link target, such as _blank. Used only with <see cref="Href"/>.</summary>
        public string Target { get; set; }

        /// <summary>Items of a submenu that opens beside this item. An item with a submenu is not itself a command.</summary>
        public List<ContextualMenuItem> SubMenuItems { get; set; }

        /// <summary>Any value you want to carry with the item.</summary>
        public object Data { get; set; }

        /// <summary>Runs when the item is chosen, before the menu's OnItemClick.</summary>
        public Func<ContextualMenuItem, Task> OnClick { get; set; }

        public bool HasSubMenu => SubMenuItems is { Count: > 0 };
    }
}
