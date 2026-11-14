using System;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides lookups for spells, abilities, items, and string tables from the embedded resource database.
        /// </summary>
        public class ResourceTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Initializes a new instance of the <see cref="ResourceTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public ResourceTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Looks up an ability by id.
            /// </summary>
            /// <param name="id">Ability id.</param>
            /// <returns>An <see cref="IAbility"/> describing the ability, or a zeroed struct if not found.</returns>
            public IAbility GetAbility(uint id)
            {
                return (IAbility)Marshal.PtrToStructure(GetAbilityById(_instance, id), typeof(IAbility));
            }

            /// <summary>
            /// Looks up an ability by name.
            /// </summary>
            /// <param name="name">Ability name.</param>
            /// <param name="languageId">Language id.</param>
            /// <returns>An <see cref="IAbility"/> describing the ability, or a zeroed struct if not found.</returns>
            public IAbility GetAbility(string name, int languageId)
            {
                return (IAbility)Marshal.PtrToStructure(GetAbilityByName(_instance, name, languageId), typeof(IAbility));
            }

            /// <summary>
            /// Looks up an ability by its recast timer id.
            /// </summary>
            /// <param name="id">Recast timer id.</param>
            /// <returns>An <see cref="IAbility"/> describing the ability, or a zeroed struct if not found.</returns>
            public IAbility GetAbilityByTimerId(uint id)
            {
                return (IAbility)Marshal.PtrToStructure(EliteAPI.GetAbilityByTimerId(_instance, id), typeof(IAbility));
            }

            /// <summary>
            /// Looks up a spell by id.
            /// </summary>
            /// <param name="id">Spell id.</param>
            /// <returns>An <see cref="ISpell"/> describing the spell, or a zeroed struct if not found.</returns>
            public ISpell GetSpell(uint id)
            {
                return (ISpell)Marshal.PtrToStructure(GetSpellById(_instance, id), typeof(ISpell));
            }

            /// <summary>
            /// Looks up a spell by name.
            /// </summary>
            /// <param name="name">Spell name.</param>
            /// <param name="languageId">Language id.</param>
            /// <returns>An <see cref="ISpell"/> describing the spell, or a zeroed struct if not found.</returns>
            public ISpell GetSpell(string name, int languageId)
            {
                return (ISpell)Marshal.PtrToStructure(GetSpellByName(_instance, name, languageId), typeof(ISpell));
            }

            /// <summary>
            /// Looks up an item by id.
            /// </summary>
            /// <param name="id">Item id.</param>
            /// <returns>An <see cref="IItem"/> describing the item, or a zeroed struct if not found.</returns>
            public IItem GetItem(uint id)
            {
                return (IItem)Marshal.PtrToStructure(GetItemById(_instance, id), typeof(IItem));
            }

            /// <summary>
            /// Looks up an item by name.
            /// </summary>
            /// <param name="name">Item name.</param>
            /// <param name="languageId">Language id.</param>
            /// <returns>An <see cref="IItem"/> describing the item, or a zeroed struct if not found.</returns>
            public IItem GetItem(string name, int languageId)
            {
                return (IItem)Marshal.PtrToStructure(GetItemByName(_instance, name, languageId), typeof(IItem));
            }

            /// <summary>
            /// Looks up a string in the specified table by index.
            /// </summary>
            /// <param name="table">String table name.</param>
            /// <param name="index">String index within the table.</param>
            /// <param name="languageId">Language id.</param>
            /// <returns>The requested string, or <see cref="string.Empty"/> if not found.</returns>
            public string GetString(string table, uint index, int languageId)
            {
                return Marshal.PtrToStringAnsi(EliteAPI.GetString(_instance, table, index, languageId));
            }

            /// <summary>
            /// Looks up the index of a string in the specified table.
            /// </summary>
            /// <param name="table">String table name.</param>
            /// <param name="str">String to locate.</param>
            /// <param name="languageId">Language id.</param>
            /// <returns>The string index, or 0 if not found.</returns>
            public uint GetString(string table, string str, int languageId)
            {
                return GetStringIndex(_instance, table, str, languageId);
            }
        }
    }
}
