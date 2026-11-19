using System;
using System.Runtime.InteropServices;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides access to the current target and sub-target information.
        /// </summary>
        public class TargetTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Initializes a new instance of the <see cref="TargetTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public TargetTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the current main target and sub-target information into a <see cref="TargetInfo"/> struct.
            /// Live-verified on the current game client; <see cref="TargetInfo.LockedOn"/> reflects the lock-on flag at P+0x5C.
            /// </summary>
            /// <returns>A <see cref="TargetInfo"/> containing target index, id, name, health percent, and sub-target data.</returns>
            public TargetInfo GetTargetInfo()
            {
                byte[] array = new byte[Marshal.SizeOf(typeof(TargetInfo))];
                EliteAPI.GetTargetInfo(_instance, array);
                IntPtr intPtr = Marshal.AllocHGlobal(array.Length);
                Marshal.Copy(array, 0, intPtr, array.Length);
                TargetInfo result = (TargetInfo)Marshal.PtrToStructure(intPtr, typeof(TargetInfo));
                Marshal.FreeHGlobal(intPtr);
                return result;
            }

            /// <summary>
            /// Sets (or with index 0, clears) the current target by calling the game's own
            /// target setter. Live-verified on the current client.
            /// </summary>
            /// <param name="index">Entity index (0..2303) to target; 0 clears the target.</param>
            /// <returns><c>true</c> if the target was changed; otherwise, <c>false</c>.</returns>
            public bool SetTarget(int index)
            {
                return EliteAPI.SetTarget(_instance, index);
            }

            // NB: the target picker/setter detours (autotarget override) live in the
            // separate FFXI.Hooks assembly — see FFXI.Hooks.TargetHooks.
        }
    }
}
