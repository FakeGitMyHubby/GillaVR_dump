namespace Photon.Realtime;

public class RegionHandler
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ParameterDictionary> <>9__146_0; //Field offset: 0x8
		public static Action<ParameterDictionary> <>9__146_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ParameterDictionary <.ctor>b__146_0() { }

		internal void <.ctor>b__146_1(ParameterDictionary x) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Region> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <get_BestRegion>b__11_0(Region a, Region b) { }

	}

	public static Type PingImplementation; //Field offset: 0x0
	protected internal static ushort UdpPortToPing; //Field offset: 0x8
	private List<Region> <EnabledRegions>k__BackingField; //Field offset: 0x10
	private string <AvailableRegionCodes>k__BackingField; //Field offset: 0x18
	private Region bestRegionCache; //Field offset: 0x20
	private readonly List<RegionPinger> pingerList; //Field offset: 0x28
	private Action<RegionHandler> onCompleteCall; //Field offset: 0x30
	private int previousPing; //Field offset: 0x38
	private string previousSummaryProvided; //Field offset: 0x40
	private float rePingFactor; //Field offset: 0x48
	private float pingSimilarityFactor; //Field offset: 0x4C
	public int BestRegionSummaryPingLimit; //Field offset: 0x50
	private bool <IsPinging>k__BackingField; //Field offset: 0x54
	private bool <Aborted>k__BackingField; //Field offset: 0x55
	private MonoBehaviourEmpty emptyMonoBehavior; //Field offset: 0x58

	public bool Aborted
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string AvailableRegionCodes
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Region BestRegion
	{
		 get { } //Length: 820
	}

	public List<Region> EnabledRegions
	{
		 get { } //Length: 8
		protected internal set { } //Length: 8
	}

	public bool IsPinging
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string SummaryToCache
	{
		 get { } //Length: 424
	}

	public RegionHandler(ushort masterServerUdpPort = null) { }

	public void Abort() { }

	public bool get_Aborted() { }

	public string get_AvailableRegionCodes() { }

	public Region get_BestRegion() { }

	public List<Region> get_EnabledRegions() { }

	public bool get_IsPinging() { }

	public string get_SummaryToCache() { }

	public string GetResults() { }

	private static void Init() { }

	private void OnPreferredRegionPinged(Region preferredRegion) { }

	private void OnRegionDone(Region region) { }

	public bool PingAvailableRegions(Action<RegionHandler> onCompleteCallback) { }

	private bool PingEnabledRegions() { }

	public bool PingMinimumOfRegions(Action<RegionHandler> onCompleteCallback, string previousSummary) { }

	private void set_Aborted(bool value) { }

	private void set_AvailableRegionCodes(string value) { }

	protected internal void set_EnabledRegions(List<Region> value) { }

	private void set_IsPinging(bool value) { }

	public void SetRegions(OperationResponse opGetRegions, RealtimeClient client = null) { }

}

