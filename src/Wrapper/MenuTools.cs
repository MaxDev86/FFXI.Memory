using System;
using System.Text;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the active Lua/menu state.
        /// </summary>
        public class MenuTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets whether any menu is currently open. Live-verified on the current game client.
            /// </summary>
            public bool IsMenuOpen
            {
                get
                {
                    return IsMenuOpen(_instance);
                }
            }

            /// <summary>
            /// Gets the number of items in the current menu. Live-verified on the current game client.
            /// Note: the count includes hidden/unavailable entries (e.g. the Mog House main menu
            /// shows 12 items but reports 15).
            /// </summary>
            public int MenuItemCount
            {
                get
                {
                    return GetMenuItemsCount(_instance);
                }
            }

            /// <summary>
            /// Gets or sets the currently selected menu index (1-based). Live-verified on the current game client.
            /// </summary>
            public int MenuIndex
            {
                get
                {
                    return GetMenuIndex(_instance);
                }
                set
                {
                    SetMenuIndex(_instance, value);
                }
            }

            /// <summary>
            /// Gets the menu name C-string of the current menu (e.g. "menu    playermo" for the
            /// mini-menu, "menu    menuwind" / "menu    socialme" for main-menu pages 1/2).
            /// Live-verified on the current game client.
            /// </summary>
            public string MenuName
            {
                get
                {
                    byte[] array = new byte[2048];
                    if (GetMenuName(_instance, array, 2048))
                    {
                        return Encoding.GetEncoding(1252).GetString(array).Trim(default(char));
                    }

                    return string.Empty;
                }
            }

            /// <summary>
            /// Gets the dialog title text (e.g. "Revival" for the raise dialog).
            /// Sourced from the client dialog title text element; stale/empty when no dialog is open.
            /// </summary>
            public string HelpName
            {
                get
                {
                    byte[] array = new byte[2048];
                    if (GetMenuHelpName(_instance, array, 2048))
                    {
                        return Encoding.GetEncoding(1252).GetString(array).Trim(default(char));
                    }

                    return string.Empty;
                }
            }

            /// <summary>
            /// Gets the help description of the highlighted dialog option (e.g. "Accept revival.").
            /// Sourced from the client dialog help text element; stale/empty when no dialog is open.
            /// </summary>
            public string HelpDescription
            {
                get
                {
                    byte[] array = new byte[2048];
                    if (GetMenuHelpString(_instance, array, 2048))
                    {
                        return Encoding.GetEncoding(1252).GetString(array).Trim(default(char));
                    }

                    return string.Empty;
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="MenuTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public MenuTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }
        }
    }
}
