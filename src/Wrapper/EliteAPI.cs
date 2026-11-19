using System;

namespace FFXI.Memory
{
    /// <summary>
    /// Top-level API instance for reading Final Fantasy XI game memory and controlling
    /// the client. This managed replacement mirrors the public surface of the original
    /// FFXI.Memory.dll.
    /// </summary>
    public partial class EliteAPI : IDisposable
    {
        private IntPtr _instance;

        /// <summary>
        /// The opaque instance handle. Internal: consumed by the FFXI.Hooks assembly
        /// (via InternalsVisibleTo), which layers code detours on top of this engine.
        /// </summary>
        internal IntPtr Handle { get { return _instance; } }

        /// <summary>Gets or sets the auction house tool wrapper. Returns stub defaults by design (listing data is not exposed; AH navigation works via Menu).</summary>
        public AuctionHouseTools AuctionHouse { get; set; }

        /// <summary>Gets or sets the auto-follow tool wrapper. Live-verified on the current client.</summary>
        public AutoFollowTools AutoFollow { get; set; }

        /// <summary>Gets or sets the cast bar tool wrapper. Currently returns stub defaults (no data source located on the current game client).</summary>
        public CastBarTools CastBar { get; set; }

        /// <summary>Gets or sets the chat tool wrapper. Reads the built-in UDP chat feed.</summary>
        public ChatTools Chat { get; set; }

        /// <summary>Gets or sets the craft menu tool wrapper. Currently returns stub defaults (no data source located on the current game client).</summary>
        public CraftMenuTools CraftMenu { get; set; }

        /// <summary>Gets or sets the dialog tool wrapper. Currently returns stub defaults (no data source located on the current game client).</summary>
        public DialogTools Dialog { get; set; }

        /// <summary>Gets or sets the entity tool wrapper. Live-verified on the current client.</summary>
        public EntityTools Entity { get; set; }

        /// <summary>Gets or sets the fishing tool wrapper. Currently returns stub defaults (no data source located on the current game client).</summary>
        public FishTools Fish { get; set; }

        /// <summary>Gets or sets the inventory tool wrapper. Live-verified on the current client.</summary>
        public InventoryTools Inventory { get; set; }

        /// <summary>Gets or sets the menu tool wrapper. <see cref="MenuTools.IsMenuOpen"/> is live-verified; other members return stub defaults.</summary>
        public MenuTools Menu { get; set; }

        /// <summary>Gets or sets the party tool wrapper. Live-verified on the current client.</summary>
        public PartyTools Party { get; set; }

        /// <summary>Gets or sets the player tool wrapper. Live-verified on the current client.</summary>
        public PlayerTools Player { get; set; }

        /// <summary>Gets or sets the recast tool wrapper. Live-verified on the current client.</summary>
        public RecastTools Recast { get; set; }

        /// <summary>Gets or sets the resource lookup tool wrapper. Served from the embedded game database.</summary>
        public ResourceTools Resources { get; set; }

        /// <summary>Gets or sets the target tool wrapper. Live-verified on the current client.</summary>
        public TargetTools Target { get; set; }

        /// <summary>Gets or sets the trade menu tool wrapper. Currently returns stub defaults (no data source located on the current game client).</summary>
        public TradeMenuTools TradeMenu { get; set; }

        /// <summary>Gets or sets the weather tool wrapper. Live-verified on the current client.</summary>
        public WeatherTools Weather { get; set; }

        /// <summary>Gets or sets the third-party (keyboard/console/text overlay) tool wrapper.</summary>
        public ThirdPartyTools ThirdParty { get; set; }

        /// <summary>Gets or sets the Vana'diel time tool wrapper. Live-verified on the current client.</summary>
        public VanaTimeTools VanaTime { get; set; }

        /// <summary>
        /// Creates a new API instance attached to the specified game process.
        /// </summary>
        /// <param name="processId">The Windows process id of the FFXI client to attach to.</param>
        public EliteAPI(int processId)
        {
            _instance = CreateInstance(processId);
            CreateObjects(processId);
        }

        /// <summary>
        /// Releases the native instance handle and clears tool references.
        /// </summary>
        ~EliteAPI()
        {
            Cleanup();
        }

        /// <summary>
        /// Releases the native instance handle deterministically. Tabs (multi-process
        /// attachments) open and close API objects, so the finalizer alone is not
        /// enough — call sites must dispose on detach.
        /// </summary>
        public void Dispose()
        {
            Cleanup();
            GC.SuppressFinalize(this);
        }

        private void Cleanup()
        {
            try
            {
                if (_instance != IntPtr.Zero)
                {
                    DeleteInstance(_instance);
                }
            }
            catch
            {
            }

            _instance = IntPtr.Zero;
            AuctionHouse = null;
            AutoFollow = null;
            CastBar = null;
            Chat = null;
            CraftMenu = null;
            Dialog = null;
            Entity = null;
            Fish = null;
            Inventory = null;
            Menu = null;
            Party = null;
            Player = null;
            Recast = null;
            Resources = null;
            Target = null;
            TradeMenu = null;
            Weather = null;
            ThirdParty = null;
            VanaTime = null;
        }

        /// <summary>
        /// Re-initializes the API instance for a new process id.
        /// </summary>
        /// <param name="processId">The Windows process id to re-attach to.</param>
        /// <returns>true if the instance was reinitialized or newly created; otherwise false.</returns>
        public bool Reinitialize(int processId)
        {
            if (_instance != IntPtr.Zero)
            {
                return Reinitialize(_instance, processId);
            }

            _instance = CreateInstance(processId);
            CreateObjects(processId);
            return true;
        }

        private void CreateObjects(int processId)
        {
            AuctionHouse = new AuctionHouseTools(_instance);
            AutoFollow = new AutoFollowTools(_instance);
            CastBar = new CastBarTools(_instance);
            Chat = new ChatTools(_instance);
            CraftMenu = new CraftMenuTools(_instance);
            Dialog = new DialogTools(_instance);
            Entity = new EntityTools(_instance, this);
            Fish = new FishTools(_instance);
            Inventory = new InventoryTools(_instance);
            Menu = new MenuTools(_instance);
            Party = new PartyTools(_instance);
            Player = new PlayerTools(_instance, this);
            Recast = new RecastTools(_instance);
            Resources = new ResourceTools(_instance);
            Target = new TargetTools(_instance);
            TradeMenu = new TradeMenuTools(_instance);
            Weather = new WeatherTools(_instance);
            ThirdParty = new ThirdPartyTools(_instance);
            VanaTime = new VanaTimeTools(_instance);
        }

    }
}
