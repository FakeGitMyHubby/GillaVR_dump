//Type is in global namespace

public class GillaSplashGame : NetworkBehaviour
{
	private sealed class <>c__DisplayClass100_0
	{
		public byte part; //Field offset: 0x10
		public GillaSplashGame <>4__this; //Field offset: 0x18

		public <>c__DisplayClass100_0() { }

		internal bool <Count>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	private sealed class <>c__DisplayClass101_0
	{
		public int map; //Field offset: 0x10
		public GillaSplashGame <>4__this; //Field offset: 0x18

		public <>c__DisplayClass101_0() { }

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	private sealed class <>c__DisplayClass71_0
	{
		public byte index; //Field offset: 0x10

		public <>c__DisplayClass71_0() { }

		internal void <MakeMissing>b__0(NetworkRunner r, NetworkObject obj) { }

	}

	public static float VoteSeconds; //Field offset: 0x0
	public static float StartSeconds; //Field offset: 0x4
	public static float ResultsSeconds; //Field offset: 0x8
	public static float OverSeconds; //Field offset: 0xC
	public static float FirstRaceSeconds; //Field offset: 0x10
	public static float RaceSecondsLess; //Field offset: 0x14
	public static float LeastRaceSeconds; //Field offset: 0x18
	public static int DarkFromRound; //Field offset: 0x1C
	public static bool KeepGoing; //Field offset: 0x20
	public static bool RaceToTheClock; //Field offset: 0x21
	private static readonly Single<GillaSplashGame> games; //Field offset: 0x28
	private byte _Phase; //Field offset: 0x68
	private float _VoteEnds; //Field offset: 0x6C
	private SerializableDictionary<PlayerRef, byte> _Votes; //Field offset: 0x70
	private byte _Map; //Field offset: 0x78
	private int _Round; //Field offset: 0x7C
	private int _Starts; //Field offset: 0x80
	private float _PhaseEnds; //Field offset: 0x84
	private NetworkBool _Sinking; //Field offset: 0x88
	private SerializableDictionary<PlayerRef, byte> _Players; //Field offset: 0x90
	private float[] _SinkAt; //Field offset: 0x98
	private int _Layouts; //Field offset: 0xA0
	private int _PlatformCount; //Field offset: 0xA4
	private int[] _Platforms; //Field offset: 0xA8
	private int _LayoutCheck; //Field offset: 0xB0

	public static GillaSplashGame Current
	{
		 get { } //Length: 120
	}

	public bool Dark
	{
		 get { } //Length: 192
	}

	public int LayoutCheck
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int Layouts
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int Level
	{
		 get { } //Length: 132
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public byte Map
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float Now
	{
		 get { } //Length: 136
	}

	public byte Phase
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float PhaseEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int PlatformCount
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public NetworkArray<int> Platforms
	{
		 get { } //Length: 204
	}

	public NetworkDictionary<PlayerRef, byte> Players
	{
		 get { } //Length: 256
	}

	public int Round
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public NetworkArray<float> SinkAt
	{
		 get { } //Length: 204
	}

	public NetworkBool Sinking
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Solo
	{
		 get { } //Length: 132
	}

	public int Starts
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Tied
	{
		 get { } //Length: 88
	}

	public float VoteEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public NetworkDictionary<PlayerRef, byte> Votes
	{
		 get { } //Length: 256
	}

	private static GillaSplashGame() { }

	public GillaSplashGame() { }

	private void BeginGame() { }

	public int CheckNow() { }

	private void ClearSinking() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public int Count(byte part) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public static float Dimness(int round) { }

	private void EndRace() { }

	public override void FixedUpdateNetwork() { }

	private static void Forget() { }

	public static GillaSplashGame get_Current() { }

	public bool get_Dark() { }

	public int get_LayoutCheck() { }

	public int get_Layouts() { }

	public int get_Level() { }

	public bool get_Live() { }

	public byte get_Map() { }

	public float get_Now() { }

	public byte get_Phase() { }

	public float get_PhaseEnds() { }

	public int get_PlatformCount() { }

	public NetworkArray<int> get_Platforms() { }

	public NetworkDictionary<PlayerRef, byte> get_Players() { }

	public int get_Round() { }

	public NetworkArray<float> get_SinkAt() { }

	public NetworkBool get_Sinking() { }

	public bool get_Solo() { }

	public int get_Starts() { }

	public bool get_Tied() { }

	public float get_VoteEnds() { }

	public NetworkDictionary<PlayerRef, byte> get_Votes() { }

	public bool InRace(PlayerRef p) { }

	private bool InRoom(PlayerRef p) { }

	private void LayOut() { }

	public static int LevelOf(int round) { }

	private void NextRound() { }

	public static float RaceSeconds(int round) { }

	public void RPC_Died(RpcInfo info = null) { }

	protected static void RPC_Died@Invoker2665585797(in RpcInvokeContext context) { }

	public void RPC_Finished(RpcInfo info = null) { }

	protected static void RPC_Finished@Invoker3009007143(in RpcInvokeContext context) { }

	public void RPC_Stood(int platform, RpcInfo info = null) { }

	protected static void RPC_Stood@Invoker4031950739(in RpcInvokeContext context) { }

	public void RPC_Vote(byte map, RpcInfo info = null) { }

	protected static void RPC_Vote@Invoker1533595928(in RpcInvokeContext context) { }

	public void set_LayoutCheck(int value) { }

	public void set_Layouts(int value) { }

	public void set_Map(byte value) { }

	public void set_Phase(byte value) { }

	public void set_PhaseEnds(float value) { }

	public void set_PlatformCount(int value) { }

	public void set_Round(int value) { }

	public void set_Sinking(NetworkBool value) { }

	public void set_Starts(int value) { }

	public void set_VoteEnds(float value) { }

	public override void Spawned() { }

	private void StartRound() { }

	private bool StoodOn(PlayerRef p, int platform) { }

	public int VotesFor(int map) { }

}

