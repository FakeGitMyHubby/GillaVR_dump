//Type is in global namespace

[NetworkBehaviourWeaved(504)]
public class GillaSplashGame : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass102_0
	{
		public int[] counts; //Field offset: 0x10
		public int most; //Field offset: 0x18

		public <>c__DisplayClass102_0() { }

		internal bool <BeginGame>b__0(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		public byte index; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		internal void <MakeMissing>b__0(NetworkRunner r, NetworkObject obj) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		public byte part; //Field offset: 0x10
		public GillaSplashGame <>4__this; //Field offset: 0x18

		public <>c__DisplayClass98_0() { }

		internal bool <Count>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	public const byte Vote = null; //Field offset: 0x0
	private const float StoodBudget = null; //Field offset: 0x0
	public static float VoteSeconds; //Field offset: 0x0
	public const int MaxPlatforms = null; //Field offset: 0x0
	public const int MaxRounds = null; //Field offset: 0x0
	public const int Levels = null; //Field offset: 0x0
	public const int Maps = null; //Field offset: 0x0
	public const byte Dead = null; //Field offset: 0x0
	private const float StoodReach = null; //Field offset: 0x0
	public const byte Through = null; //Field offset: 0x0
	public const byte Racing = null; //Field offset: 0x0
	public const byte Over = null; //Field offset: 0x0
	public const byte Results = null; //Field offset: 0x0
	public const byte Race = null; //Field offset: 0x0
	public const byte Start = null; //Field offset: 0x0
	public const byte Out = null; //Field offset: 0x0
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
	[DefaultForProperty("Phase", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _Phase; //Field offset: 0x68
	[DefaultForProperty("VoteEnds", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float _VoteEnds; //Field offset: 0x6C
	[DefaultForProperty("Votes", 2, 119)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private SerializableDictionary<PlayerRef, byte> _Votes; //Field offset: 0x70
	[DefaultForProperty("Map", 121, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _Map; //Field offset: 0x78
	[DefaultForProperty("Round", 122, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _Round; //Field offset: 0x7C
	[DefaultForProperty("Starts", 123, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _Starts; //Field offset: 0x80
	[DefaultForProperty("PhaseEnds", 124, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float _PhaseEnds; //Field offset: 0x84
	[DefaultForProperty("Sinking", 125, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private NetworkBool _Sinking; //Field offset: 0x88
	[DefaultForProperty("Players", 126, 119)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private SerializableDictionary<PlayerRef, byte> _Players; //Field offset: 0x90
	[DefaultForProperty("SinkAt", 245, 128)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float[] _SinkAt; //Field offset: 0x98
	[DefaultForProperty("Layouts", 373, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _Layouts; //Field offset: 0xA0
	[DefaultForProperty("PlatformCount", 374, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _PlatformCount; //Field offset: 0xA4
	[DefaultForProperty("Platforms", 375, 128)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int[] _Platforms; //Field offset: 0xA8
	[DefaultForProperty("LayoutCheck", 503, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _LayoutCheck; //Field offset: 0xB0

	public static GillaSplashGame Current
	{
		 get { } //Length: 120
	}

	public bool Dark
	{
		 get { } //Length: 192
	}

	[Networked]
	[NetworkedWeaved(503, 1)]
	public int LayoutCheck
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(373, 1)]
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

	[Networked]
	[NetworkedWeaved(121, 1)]
	public byte Map
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float Now
	{
		 get { } //Length: 136
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	public byte Phase
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(124, 1)]
	public float PhaseEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(374, 1)]
	public int PlatformCount
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(128)]
	[Networked]
	[NetworkedWeavedArray(128, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Int32, Fusion.MetaConstant1>))]
	[NetworkedWeaved(375, 128)]
	public NetworkArray<int> Platforms
	{
		 get { } //Length: 204
	}

	[Capacity(24)]
	[Networked]
	[NetworkedWeaved(126, 119)]
	[NetworkedWeavedDictionary(29, 1, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<Fusion.PlayerRef, Fusion.MetaConstant1>), typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	public NetworkDictionary<PlayerRef, byte> Players
	{
		 get { } //Length: 256
	}

	[Networked]
	[NetworkedWeaved(122, 1)]
	public int Round
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(128)]
	[Networked]
	[NetworkedWeavedArray(128, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Single, Fusion.MetaConstant1>))]
	[NetworkedWeaved(245, 128)]
	public NetworkArray<float> SinkAt
	{
		 get { } //Length: 204
	}

	[Networked]
	[NetworkedWeaved(125, 1)]
	public NetworkBool Sinking
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(123, 1)]
	public int Starts
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Tied
	{
		 get { } //Length: 88
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	public float VoteEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(24)]
	[Networked]
	[NetworkedWeaved(2, 119)]
	[NetworkedWeavedDictionary(29, 1, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<Fusion.PlayerRef, Fusion.MetaConstant1>), typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	public NetworkDictionary<PlayerRef, byte> Votes
	{
		 get { } //Length: 256
	}

	private static GillaSplashGame() { }

	public GillaSplashGame() { }

	private void BeginGame() { }

	public int CheckNow() { }

	private void ClearSinking() { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public int Count(byte part) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public static float Dimness(int round) { }

	private void EndRace() { }

	public override void FixedUpdateNetwork() { }

	[RuntimeInitializeOnLoadMethod(4)]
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

	[Rpc(7, 1, Key = 2665585797)]
	public void RPC_Died(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2665585797)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Died@Invoker2665585797(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 3009007143)]
	public void RPC_Finished(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3009007143)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Finished@Invoker3009007143(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 4031950739)]
	public void RPC_Stood(int platform, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4031950739)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Stood@Invoker4031950739(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 1533595928)]
	public void RPC_Vote(byte map, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1533595928)]
	[Preserve]
	[WeaverGenerated]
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

