//Type is in global namespace

public class GillaModeRound : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerRef, PlayerRef> <>9__210_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PlayerRef <DrawMany>b__210_2(PlayerRef p) { }

	}

	private sealed class <>c__DisplayClass178_0
	{
		public PlayerRef besides; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass178_0() { }

		internal bool <HuntersIn>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	private sealed class <>c__DisplayClass183_0
	{
		public int[] counts; //Field offset: 0x10
		public int most; //Field offset: 0x18

		public <>c__DisplayClass183_0() { }

		internal bool <PickMode>b__0(int i) { }

	}

	private sealed class <>c__DisplayClass184_0
	{
		public int mode; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass184_0() { }

		internal bool <ModeVotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	private sealed class <>c__DisplayClass193_0
	{
		public int map; //Field offset: 0x10
		public GillaModeRound <>4__this; //Field offset: 0x18

		public <>c__DisplayClass193_0() { }

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	private sealed class <>c__DisplayClass196_0
	{
		public int[] counts; //Field offset: 0x10

		public <>c__DisplayClass196_0() { }

		internal int <MapChosen>b__0(int i) { }

	}

	private sealed class <>c__DisplayClass196_1
	{
		public int most; //Field offset: 0x10
		public <>c__DisplayClass196_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass196_1() { }

		internal bool <MapChosen>b__1(int i) { }

	}

	private sealed class <>c__DisplayClass206_0
	{
		public int n; //Field offset: 0x10
		public int k; //Field offset: 0x14

		public <>c__DisplayClass206_0() { }

		internal double <Chances>b__0(int w) { }

	}

	private sealed class <>c__DisplayClass210_0
	{
		public Dictionary<PlayerRef, int> waited; //Field offset: 0x10
		public int n; //Field offset: 0x18
		public int k; //Field offset: 0x1C
		public List<PlayerRef> picked; //Field offset: 0x20
		public HashSet<PlayerRef> due; //Field offset: 0x28
		public Dictionary<PlayerRef, int> next; //Field offset: 0x30
		public int dueAt; //Field offset: 0x38

		public <>c__DisplayClass210_0() { }

		internal int <DrawMany>b__0(PlayerRef p) { }

		internal double <DrawMany>b__1(int w) { }

		internal int <DrawMany>b__3(PlayerRef p) { }

		internal bool <DrawMany>b__4(PlayerRef p) { }

	}

	public class Zone
	{
		public string name; //Field offset: 0x10
		public Bounds[] boxes; //Field offset: 0x18
		public Renderer[] drawn; //Field offset: 0x20

		public Zone() { }

	}

	public static int MimicLeast; //Field offset: 0x0
	public static int TwoMonstersLeast; //Field offset: 0x4
	public static float VoteSeconds; //Field offset: 0x8
	public static float HuntSeconds; //Field offset: 0xC
	public static float OverSeconds; //Field offset: 0x10
	public static float ModeSeconds; //Field offset: 0x14
	public static float BigHuntSeconds; //Field offset: 0x18
	public static int BigHunt; //Field offset: 0x1C
	public static int LeastPlayers; //Field offset: 0x20
	public static bool HeldForTest; //Field offset: 0x24
	public static int TwoMonstersFrom; //Field offset: 0x28
	public static bool EveryMapForTest; //Field offset: 0x2C
	private static readonly Single<GillaModeRound> rounds; //Field offset: 0x30
	private byte _Phase; //Field offset: 0x68
	private float _VoteEnds; //Field offset: 0x6C
	private SerializableDictionary<PlayerRef, byte> _Votes; //Field offset: 0x70
	private byte _Map; //Field offset: 0x78
	private PlayerRef _Monster; //Field offset: 0x79
	private int _Round; //Field offset: 0x80
	private float _HuntEnds; //Field offset: 0x84
	private float _OverEnds; //Field offset: 0x88
	private SerializableDictionary<PlayerRef, byte> _Players; //Field offset: 0x90
	private byte _Winner; //Field offset: 0x98
	private SerializableDictionary<PlayerRef, byte> _Turns; //Field offset: 0xA0
	private byte _Mode; //Field offset: 0xA8
	private float _ModeEnds; //Field offset: 0xAC
	private SerializableDictionary<PlayerRef, byte> _ModeVotes; //Field offset: 0xB0
	private byte _StartApes; //Field offset: 0xB8
	private byte _StartMonsters; //Field offset: 0xB9
	private ushort _HuntFor; //Field offset: 0xBA
	private PlayerRef _PanelBy; //Field offset: 0xBC
	private byte _PanelMap; //Field offset: 0xC0
	private byte _PanelMode; //Field offset: 0xC1
	private byte _PanelMinutes; //Field offset: 0xC2
	private SerializableDictionary<PlayerRef, byte> _PanelMonsters; //Field offset: 0xC8
	private byte _Chose; //Field offset: 0xD0
	private byte _PanelQuiet; //Field offset: 0xD1
	private int[] offer; //Field offset: 0xD8
	private string offerRoom; //Field offset: 0xE0
	private int offerHunt; //Field offset: 0xE8
	private int offerMaps; //Field offset: 0xEC
	private bool offerEvery; //Field offset: 0xF0

	public bool AnnouncerOff
	{
		 get { } //Length: 52
	}

	public byte Chose
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public static GillaModeRound Current
	{
		 get { } //Length: 120
	}

	public bool Enough
	{
		 get { } //Length: 224
	}

	public float HuntEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public ushort HuntFor
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float HuntLength
	{
		 get { } //Length: 212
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

	public static int MapsHere
	{
		 get { } //Length: 476
	}

	public bool MimicOpen
	{
		 get { } //Length: 220
	}

	public byte Mode
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float ModeEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public NetworkDictionary<PlayerRef, byte> ModeVotes
	{
		 get { } //Length: 256
	}

	public PlayerRef Monster
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int MonstersNext
	{
		 get { } //Length: 268
	}

	public byte NextMode
	{
		 get { } //Length: 280
	}

	public float Now
	{
		 get { } //Length: 136
	}

	public int[] OfferedNow
	{
		 get { } //Length: 360
	}

	public int OfferHunt
	{
		 get { } //Length: 76
	}

	public float OverEnds
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public PlayerRef PanelBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public byte PanelMap
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int PanelMapNow
	{
		 get { } //Length: 84
	}

	public byte PanelMinutes
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int PanelMinutesNow
	{
		 get { } //Length: 80
	}

	public byte PanelMode
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int PanelModeNow
	{
		 get { } //Length: 84
	}

	public NetworkDictionary<PlayerRef, byte> PanelMonsters
	{
		 get { } //Length: 256
	}

	public bool PanelOn
	{
		 get { } //Length: 88
	}

	public int PanelPicked
	{
		 get { } //Length: 252
	}

	public byte PanelQuiet
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public byte Phase
	{
		 get { } //Length: 92
		 set { } //Length: 92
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

	public byte StartApes
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public byte StartMonsters
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public NetworkDictionary<PlayerRef, byte> Turns
	{
		 get { } //Length: 256
	}

	public bool TwoMonstersOpen
	{
		 get { } //Length: 220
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

	public byte Winner
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaModeRound() { }

	public GillaModeRound() { }

	private bool <FixedUpdateNetwork>b__195_0(KeyValuePair<PlayerRef, byte> kv) { }

	private bool <FixedUpdateNetwork>b__195_1(PlayerRef p) { }

	private bool <get_PanelPicked>b__141_0(KeyValuePair<PlayerRef, byte> kv) { }

	public ValueTuple<int, int> Apes() { }

	public bool BaresEyes(PlayerRef p) { }

	private void Begin() { }

	public static Dictionary<PlayerRef, float> Chances(IEnumerable<PlayerRef> everyone, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, int monsters = null) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public bool Disguised(PlayerRef p) { }

	public static PlayerRef Draw(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll) { }

	public static List<PlayerRef> DrawMany(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll, int monsters) { }

	public static int DueAfter(int players, int monsters = null) { }

	private bool DueOf(PlayerRef p) { }

	private void End(byte winner) { }

	public override void FixedUpdateNetwork() { }

	private static void Fresh() { }

	public bool get_AnnouncerOff() { }

	public byte get_Chose() { }

	public static GillaModeRound get_Current() { }

	public bool get_Enough() { }

	public float get_HuntEnds() { }

	public ushort get_HuntFor() { }

	public float get_HuntLength() { }

	public bool get_Live() { }

	public byte get_Map() { }

	public static int get_MapsHere() { }

	public bool get_MimicOpen() { }

	public byte get_Mode() { }

	public float get_ModeEnds() { }

	public NetworkDictionary<PlayerRef, byte> get_ModeVotes() { }

	public PlayerRef get_Monster() { }

	public int get_MonstersNext() { }

	public byte get_NextMode() { }

	public float get_Now() { }

	public int[] get_OfferedNow() { }

	public int get_OfferHunt() { }

	public float get_OverEnds() { }

	public PlayerRef get_PanelBy() { }

	public byte get_PanelMap() { }

	public int get_PanelMapNow() { }

	public byte get_PanelMinutes() { }

	public int get_PanelMinutesNow() { }

	public byte get_PanelMode() { }

	public int get_PanelModeNow() { }

	public NetworkDictionary<PlayerRef, byte> get_PanelMonsters() { }

	public bool get_PanelOn() { }

	public int get_PanelPicked() { }

	public byte get_PanelQuiet() { }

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

	public static float NormalLength(int players) { }

	public static int[] Offered(string room, int hunt, int maps) { }

	public bool OnOfferNow(int map) { }

	public bool OthersTurn(PlayerRef p) { }

	public static bool OthersTurnOf(IEnumerable<PlayerRef> here, PlayerRef p, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, float chance) { }

	public static byte Outcome(byte mode, int startApes, int alive, int huntersIn, bool monsterIn, bool timeUp) { }

	public bool PanelPicks(PlayerRef p) { }

	public static bool PanelRoom(NetworkRunner runner) { }

	public static byte PartWhenOut(byte mode, byte part) { }

	public static byte PickMode(int[] counts, Func<float> roll) { }

	private List<PlayerRef> PickMonsters(List<PlayerRef> everyone, int monsters) { }

	private static void Picks(int[] waits, bool[] dues, double[] weights, bool[] taken, double reach, int picks, double[] share) { }

	private static double Pull(int[] waits, bool[] dues, double[] weights, int most, int i) { }

	public override void Render() { }

	public void RPC_ModeVote(byte mode, RpcInfo info = null) { }

	protected static void RPC_ModeVote@Invoker855452797(in RpcInvokeContext context) { }

	public void RPC_Out(RpcInfo info = null) { }

	protected static void RPC_Out@Invoker2511415377(in RpcInvokeContext context) { }

	public void RPC_Panel(byte what, byte value, PlayerRef who, RpcInfo info = null) { }

	protected static void RPC_Panel@Invoker2384867985(in RpcInvokeContext context) { }

	public void RPC_Vote(byte map, RpcInfo info = null) { }

	protected static void RPC_Vote@Invoker1408835608(in RpcInvokeContext context) { }

	public void set_Chose(byte value) { }

	public void set_HuntEnds(float value) { }

	public void set_HuntFor(ushort value) { }

	public void set_Map(byte value) { }

	public void set_Mode(byte value) { }

	public void set_ModeEnds(float value) { }

	public void set_Monster(PlayerRef value) { }

	public void set_OverEnds(float value) { }

	public void set_PanelBy(PlayerRef value) { }

	public void set_PanelMap(byte value) { }

	public void set_PanelMinutes(byte value) { }

	public void set_PanelMode(byte value) { }

	public void set_PanelQuiet(byte value) { }

	public void set_Phase(byte value) { }

	public void set_Round(int value) { }

	public void set_StartApes(byte value) { }

	public void set_StartMonsters(byte value) { }

	public void set_VoteEnds(float value) { }

	public void set_Winner(byte value) { }

	public override void Spawned() { }

	private void StartNow() { }

	public int VotesFor(int map) { }

	public static int Waited(IDictionary<PlayerRef, int> waited, PlayerRef p) { }

	private int WaitedOf(PlayerRef p) { }

	public static double Weight(int rounds, int players, int monsters = null) { }

}

