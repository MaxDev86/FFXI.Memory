using System;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Provides read/write access to the client's auto-follow state.
        /// Live-verified on the current game client.
        /// </summary>
        public class AutoFollowTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets or sets whether the local player is currently auto-following.
            /// </summary>
            public bool IsAutoFollowing
            {
                get
                {
                    return IsAutoFollowing(_instance);
                }
                set
                {
                    SetAutoFollow(_instance, value);
                }
            }

            /// <summary>
            /// Gets the entity index (0..2303 entity-array slot) of the auto-follow target.
            /// </summary>
            public uint TargetIndex
            {
                get
                {
                    return GetAutoFollowTargetIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the server-assigned entity id of the auto-follow target.
            /// </summary>
            public uint TargetId
            {
                get
                {
                    return GetAutoFollowTargetId(_instance);
                }
            }

            /// <summary>
            /// Gets the entity index (0..2303 entity-array slot) actually being followed.
            /// </summary>
            public uint FollowIndex
            {
                get
                {
                    return GetAutoFollowFollowIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the server-assigned entity id actually being followed.
            /// </summary>
            public uint FollowId
            {
                get
                {
                    return GetAutoFollowFollowId(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="AutoFollowTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public AutoFollowTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Writes the target/follow index and id values into the auto-follow state struct.
            /// </summary>
            /// <param name="targetIndex">Target entity index (0..2303).</param>
            /// <param name="targetId">Target server-assigned entity id.</param>
            /// <param name="followIndex">Follow entity index (0..2303).</param>
            /// <param name="followId">Follow server-assigned entity id.</param>
            /// <returns><c>true</c> if all values were written successfully; otherwise, <c>false</c>.</returns>
            public bool SetAutoFollowInfo(uint targetIndex, uint targetId, uint followIndex, uint followId)
            {
                return EliteAPI.SetAutoFollowInfo(_instance, targetIndex, targetId, followIndex, followId);
            }

            /// <summary>
            /// Writes the destination world coordinates into the auto-follow coordinate struct.
            /// </summary>
            /// <param name="fX">Destination X world coordinate.</param>
            /// <param name="fY">Destination Y world coordinate.</param>
            /// <param name="fZ">Destination Z world coordinate.</param>
            /// <returns><c>true</c> if the coordinates were written successfully; otherwise, <c>false</c>.</returns>
            public bool SetAutoFollowCoords(float fX, float fY, float fZ)
            {
                return EliteAPI.SetAutoFollowCoords(_instance, fX, fY, fZ);
            }
        }
    }
}
