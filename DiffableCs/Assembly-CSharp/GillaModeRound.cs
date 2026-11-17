//Type is in global namespace

[NetworkBehaviourWeaved(488)]
public class GillaModeRound : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<string> <>9__4_0; //Field offset: 0x8
		public static Action<string> <>9__4_1; //Field offset: 0x10
		public static Action<string> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <AskOnce>b__4_0(string _) { }

		internal void <AskOnce>b__4_1(string _) { }

		internal void <AskOnce>b__4_2(string _) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<float> <>9__116_0; //Field offset: 0x8
		public static Func<double> <>9__117_0; //Field offset: 0x10
		public static Func<PlayerRef, PlayerRef> <>9__129_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float <Begin>b__116_0() { }

		internal PlayerRef <DrawMany>b__129_2(PlayerRef p) { }

		internal double <PickMonsters>b__117_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass100_0
	{
		public PlayerRef besides; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass100_0() { }

		internal bool <HuntersIn>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass103_0
	{
		public int[] counts; //Field offset: 0x10
		public int most; //Field offset: 0x18

		public <>c__DisplayClass103_0() { }

		internal bool <PickMode>b__0(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass104_0
	{
		public int mode; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass104_0() { }

		internal bool <ModeVotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		public int map; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass112_0() { }

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		public int[] counts; //Field offset: 0x10
		public int most; //Field offset: 0x18

		public <>c__DisplayClass115_0() { }

		internal bool <MapChosen>b__0(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass125_0
	{
		public int n; //Field offset: 0x10
		public int k; //Field offset: 0x14

		public <>c__DisplayClass125_0() { }

		internal double <Chances>b__0(int w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		public Dictionary<PlayerRef, int> waited; //Field offset: 0x10
		public int n; //Field offset: 0x18
		public int k; //Field offset: 0x1C
		public List<PlayerRef> picked; //Field offset: 0x20
		public HashSet<PlayerRef> due; //Field offset: 0x28
		public Dictionary<PlayerRef, int> next; //Field offset: 0x30
		public int dueAt; //Field offset: 0x38

		public <>c__DisplayClass129_0() { }

		internal int <DrawMany>b__0(PlayerRef p) { }

		internal double <DrawMany>b__1(int w) { }

		internal int <DrawMany>b__3(PlayerRef p) { }

		internal bool <DrawMany>b__4(PlayerRef p) { }

	}

	public const byte Vote = null; //Field offset: 0x0
	public const int NewcomerWait = null; //Field offset: 0x0
	public const int MostMonsters = null; //Field offset: 0x0
	public const int DueBit = null; //Field offset: 0x0
	public static int TwoMonstersLeast; //Field offset: 0x0
	public const int Modes = null; //Field offset: 0x0
	public const byte TwoMonsters = null; //Field offset: 0x0
	public const byte Infection = null; //Field offset: 0x0
	public const byte OneMonster = null; //Field offset: 0x0
	public const int MostWait = null; //Field offset: 0x0
	public const byte ApesWin = null; //Field offset: 0x0
	public const byte MonsterWins = null; //Field offset: 0x0
	public const byte Hunter = null; //Field offset: 0x0
	public const byte Dead = null; //Field offset: 0x0
	public const byte Alive = null; //Field offset: 0x0
	public const byte ModePick = null; //Field offset: 0x0
	public const byte Hunt = null; //Field offset: 0x0
	public const byte Over = null; //Field offset: 0x0
	public const int Maps = null; //Field offset: 0x0
	public static float VoteSeconds; //Field offset: 0x4
	public static float HuntSeconds; //Field offset: 0x8
	public static float OverSeconds; //Field offset: 0xC
	public static float ModeSeconds; //Field offset: 0x10
	public static float BigHuntSeconds; //Field offset: 0x14
	public static int BigHunt; //Field offset: 0x18
	public static int LeastPlayers; //Field offset: 0x1C
	public static bool HeldForTest; //Field offset: 0x20
	public static int TwoMonstersFrom; //Field offset: 0x24
	private static readonly Single<GillaModeRound> rounds; //Field offset: 0x28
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
	[DefaultForProperty("Monster", 122, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private PlayerRef _Monster; //Field offset: 0x79
	[DefaultForProperty("Round", 123, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private int _Round; //Field offset: 0x80
	[DefaultForProperty("HuntEnds", 124, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float _HuntEnds; //Field offset: 0x84
	[DefaultForProperty("OverEnds", 125, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float _OverEnds; //Field offset: 0x88
	[DefaultForProperty("Players", 126, 119)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private SerializableDictionary<PlayerRef, byte> _Players; //Field offset: 0x90
	[DefaultForProperty("Winner", 245, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _Winner; //Field offset: 0x98
	[DefaultForProperty("Turns", 246, 119)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private SerializableDictionary<PlayerRef, byte> _Turns; //Field offset: 0xA0
	[DefaultForProperty("Mode", 365, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _Mode; //Field offset: 0xA8
	[DefaultForProperty("ModeEnds", 366, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private float _ModeEnds; //Field offset: 0xAC
	[DefaultForProperty("ModeVotes", 367, 119)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private SerializableDictionary<PlayerRef, byte> _ModeVotes; //Field offset: 0xB0
	[DefaultForProperty("StartApes", 486, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _StartApes; //Field offset: 0xB8
	[DefaultForProperty("StartMonsters", 487, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _StartMonsters; //Field offset: 0xB9

	public static GillaModeRound Current
	{
		 get { } //Length: 120
	}

	public bool Enough
	{
		 get { } //Length: 224
	}

	[Networked]
	[NetworkedWeaved(124, 1)]
	public float HuntEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float HuntLength
	{
		 get { } //Length: 256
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

	[Networked]
	[NetworkedWeaved(365, 1)]
	public byte Mode
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(366, 1)]
	public float ModeEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(24)]
	[Networked]
	[NetworkedWeaved(367, 119)]
	[NetworkedWeavedDictionary(29, 1, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<Fusion.PlayerRef, Fusion.MetaConstant1>), typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	public NetworkDictionary<PlayerRef, byte> ModeVotes
	{
		 get { } //Length: 256
	}

	[Networked]
	[NetworkedWeaved(122, 1)]
	public PlayerRef Monster
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int MonstersNext
	{
		 get { } //Length: 236
	}

	public byte NextMode
	{
		 get { } //Length: 224
	}

	public float Now
	{
		 get { } //Length: 136
	}

	[Networked]
	[NetworkedWeaved(125, 1)]
	public float OverEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	public byte Phase
	{
		 get { } //Length: 92
		 set { } //Length: 92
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
	[NetworkedWeaved(123, 1)]
	public int Round
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(486, 1)]
	public byte StartApes
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(487, 1)]
	public byte StartMonsters
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(24)]
	[Networked]
	[NetworkedWeaved(246, 119)]
	[NetworkedWeavedDictionary(29, 1, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<Fusion.PlayerRef, Fusion.MetaConstant1>), typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	public NetworkDictionary<PlayerRef, byte> Turns
	{
		 get { } //Length: 256
	}

	public bool TwoMonstersOpen
	{
		 get { } //Length: 220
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

	[Networked]
	[NetworkedWeaved(245, 1)]
	public byte Winner
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaModeRound() { }

	public GillaModeRound() { }

	[CompilerGenerated]
	private bool <FixedUpdateNetwork>b__114_0(KeyValuePair<PlayerRef, byte> kv) { }

	[CompilerGenerated]
	private bool <FixedUpdateNetwork>b__114_1(PlayerRef p) { }

	public ValueTuple<int, int> Apes() { }

	private void Begin() { }

	public static Dictionary<PlayerRef, float> Chances(IEnumerable<PlayerRef> everyone, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, int monsters = null) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public static PlayerRef Draw(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll) { }

	public static List<PlayerRef> DrawMany(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll, int monsters) { }

	public static int DueAfter(int players, int monsters = null) { }

	private bool DueOf(PlayerRef p) { }

	private void End(byte winner) { }

	public override void FixedUpdateNetwork() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	public static GillaModeRound get_Current() { }

	public bool get_Enough() { }

	public float get_HuntEnds() { }

	public float get_HuntLength() { }

	public bool get_Live() { }

	public byte get_Map() { }

	public byte get_Mode() { }

	public float get_ModeEnds() { }

	public NetworkDictionary<PlayerRef, byte> get_ModeVotes() { }

	public PlayerRef get_Monster() { }

	public int get_MonstersNext() { }

	public byte get_NextMode() { }

	public float get_Now() { }

	public float get_OverEnds() { }

	public byte get_Phase() { }

	public NetworkDictionary<PlayerRef, byte> get_Players() { }

	public int get_Round() { }

	public byte get_StartApes() { }

	public byte get_StartMonsters() { }

	public NetworkDictionary<PlayerRef, byte> get_Turns() { }

	public bool get_TwoMonstersOpen() { }

	public float get_VoteEnds() { }

	public NetworkDictionary<PlayerRef, byte> get_Votes() { }

	public byte get_Winner() { }

	public static double Growth(int players, int monsters = null) { }

	public int HuntersIn(PlayerRef besides = null) { }

	public bool Hunting(PlayerRef p) { }

	private bool InRoom(PlayerRef p) { }

	public bool IsOut(PlayerRef p) { }

	private static int Longest(int[] waits, bool[] dues, bool[] taken, ref int left) { }

	private void MapChosen() { }

	public static bool ModeAllowed(int mode, int players) { }

	private int[] ModeCounts() { }

	public int ModeVotesFor(int mode) { }

	public float MonsterChance(PlayerRef p) { }

	public static int MonstersFor(int players) { }

	public static int MonstersFor(byte mode, int players) { }

	public bool OthersTurn(PlayerRef p) { }

	public static bool OthersTurnOf(IEnumerable<PlayerRef> here, PlayerRef p, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, float chance) { }

	public static byte Outcome(byte mode, int startApes, int alive, int huntersIn, bool monsterIn, bool timeUp) { }

	public static byte PartWhenOut(byte mode, byte part) { }

	public static byte PickMode(int[] counts, Func<float> roll) { }

	private List<PlayerRef> PickMonsters(List<PlayerRef> everyone, int monsters) { }

	private static void Picks(int[] waits, bool[] dues, double[] weights, bool[] taken, double reach, int picks, double[] share) { }

	private static double Pull(int[] waits, bool[] dues, double[] weights, int most, int i) { }

	[Rpc(7, 1, Key = 855452797)]
	public void RPC_ModeVote(byte mode, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(855452797)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_ModeVote@Invoker855452797(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 2511415377)]
	public void RPC_Out(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2511415377)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Out@Invoker2511415377(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 1408835608)]
	public void RPC_Vote(byte map, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1408835608)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Vote@Invoker1408835608(in RpcInvokeContext context) { }

	public void set_HuntEnds(float value) { }

	public void set_Map(byte value) { }

	public void set_Mode(byte value) { }

	public void set_ModeEnds(float value) { }

	public void set_Monster(PlayerRef value) { }

	public void set_OverEnds(float value) { }

	public void set_Phase(byte value) { }

	public void set_Round(int value) { }

	public void set_StartApes(byte value) { }

	public void set_StartMonsters(byte value) { }

	public void set_VoteEnds(float value) { }

	public void set_Winner(byte value) { }

	public override void Spawned() { }

	public int VotesFor(int map) { }

	public static int Waited(IDictionary<PlayerRef, int> waited, PlayerRef p) { }

	private int WaitedOf(PlayerRef p) { }

	public static double Weight(int rounds, int players, int monsters = null) { }

}

