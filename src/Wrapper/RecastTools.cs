using System;
using System.Collections.Generic;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to ability and spell recast timers.
        /// </summary>
        public class RecastTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Initializes a new instance of the <see cref="RecastTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public RecastTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Gets the ability timer id at the specified recast slot index. Live-verified on the current game client.
            /// </summary>
            /// <param name="index">Recast slot index (0..31).</param>
            /// <returns>The ability timer id, or 0 if the slot is empty.</returns>
            public int GetAbilityId(int index)
            {
                return EliteAPI.GetAbilityId(_instance, index);
            }

            /// <summary>
            /// Collects all non-zero ability timer ids from recast slots 0..31.
            /// </summary>
            /// <returns>A list of ability timer ids, starting with a leading 0 entry for compatibility.</returns>
            public List<int> GetAbilityIds()
            {
                List<int> list = new List<int> { 0 };
                for (int i = 0; i < 32; i++)
                {
                    int abilityId = EliteAPI.GetAbilityId(_instance, i);
                    if (abilityId != 0)
                    {
                        list.Add(abilityId);
                    }
                }

                return list;
            }

            /// <summary>
            /// Gets the remaining recast time for the ability at the specified recast slot index. Live-verified on the current game client.
            /// </summary>
            /// <param name="index">Recast slot index (0..31).</param>
            /// <returns>Remaining recast time in seconds, or 0 if ready.</returns>
            public int GetAbilityRecast(int index)
            {
                return EliteAPI.GetAbilityRecast(_instance, index);
            }

            /// <summary>
            /// Gets the remaining recast time for the spell at the specified spell index. Live-verified on the current game client.
            /// </summary>
            /// <param name="index">Spell index.</param>
            /// <returns>The client's raw remaining-recast counter (not converted to seconds), or 0 if ready.</returns>
            public int GetSpellRecast(int index)
            {
                return EliteAPI.GetSpellRecast(_instance, index);
            }
        }
    }
}
