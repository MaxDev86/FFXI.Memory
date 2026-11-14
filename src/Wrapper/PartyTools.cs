using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to party and alliance information.
        /// </summary>
        public class PartyTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Initializes a new instance of the <see cref="PartyTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public PartyTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the alliance leader ids and derived party visibility/counts. Live-verified on the current game client.
            /// </summary>
            /// <returns>An <see cref="AllianceInfo"/> struct, or a zeroed struct if unavailable.</returns>
            public AllianceInfo GetAllianceInfo()
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(AllianceInfo))];
                if (!EliteAPI.GetAllianceInfo(_instance, array))
                {
                    return new AllianceInfo();
                }

                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                AllianceInfo result = (AllianceInfo)Marshal.PtrToStructure(intPtr, typeof(AllianceInfo));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }

            /// <summary>
            /// Reads all 18 party/alliance member records. Live-verified on the current game client.
            /// </summary>
            /// <returns>A list of <see cref="PartyMember"/> values (slots 0..17).</returns>
            public List<PartyMember> GetPartyMembers()
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(PartyMember)) * 18];
                if (!EliteAPI.GetPartyMembers(_instance, array))
                {
                    return new List<PartyMember>();
                }

                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                List<PartyMember> list = new List<PartyMember>();
                for (int i = 0; i < 18; i++)
                {
                    PartyMember item = (PartyMember)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt32() + i * Marshal.SizeOf(typeof(PartyMember))), typeof(PartyMember));
                    list.Add(item);
                }

                Marshal.FreeHGlobal(intPtr);
                return list;
            }

            /// <summary>
            /// Reads a single party/alliance member record by index.
            /// </summary>
            /// <param name="index">Member index (0..17).</param>
            /// <returns>A <see cref="PartyMember"/> struct, or a zeroed struct if unavailable.</returns>
            public PartyMember GetPartyMember(int index)
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(PartyMember)) * 18];
                if (!EliteAPI.GetPartyMembers(_instance, array))
                {
                    return new PartyMember();
                }

                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                PartyMember result = (PartyMember)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt32() + index * Marshal.SizeOf(typeof(PartyMember))), typeof(PartyMember));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }
        }
    }
}
