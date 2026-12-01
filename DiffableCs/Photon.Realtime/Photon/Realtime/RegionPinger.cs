namespace Photon.Realtime;

public class RegionPinger
{
	private sealed class <>c__DisplayClass36_0
	{
		public string prevBestRegionCode; //Field offset: 0x10

		public <>c__DisplayClass36_0() { }

		internal bool <PingMinimumOfRegions>b__0(Region r) { }

	}

	public static int Attempts; //Field offset: 0x0
	public static int MaxMillisecondsPerPing; //Field offset: 0x4
	public static int PingWhenFailed; //Field offset: 0x8
	public int CurrentAttempt; //Field offset: 0x10
	private bool <Done>k__BackingField; //Field offset: 0x14
	private bool <Aborted>k__BackingField; //Field offset: 0x15
	private Action<Region> onDoneCall; //Field offset: 0x18
	private PhotonPing ping; //Field offset: 0x20
	private List<int> rttResults; //Field offset: 0x28
	private Region region; //Field offset: 0x30
	private string regionAddress; //Field offset: 0x38

	public bool Aborted
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool Done
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static RegionPinger() { }

	public RegionPinger(Region region, Action<Region> onDoneCallback) { }

	private void <Start>b__20_0(object o) { }

	protected internal void Abort() { }

	public bool get_Aborted() { }

	public bool get_Done() { }

	private PhotonPing GetPingImplementation() { }

	public string GetResults() { }

	public static void InitStatic() { }

	protected internal IEnumerator RegionPingCoroutine() { }

	protected internal bool RegionPingThreaded() { }

	public static string ResolveHost(string hostName) { }

	internal void set_Aborted(bool value) { }

	private void set_Done(bool value) { }

	public bool Start() { }

}

