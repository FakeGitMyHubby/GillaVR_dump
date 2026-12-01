//Type is in global namespace

public class GillaItemNet : NetworkBehaviour, T, Func<int, ValueTuple<Vector2, bool, bool, float>>
{
	private sealed class <>c__DisplayClass45_0
	{
		public GillaItemDirector <>4__this; //Field offset: 0x10
		public bool online; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		internal bool <Lying>b__0(GillaItem i) { }

	}

	public enum Arrival : byte
	{
		Kept = null,
		Far = null,
		TooManyOfKind = null,
		TooMany = null,
	}

	public struct Seen
	{
		public Sort sort; //Field offset: 0x0
		public bool owner; //Field offset: 0x1
		public bool master; //Field offset: 0x2
		public bool settled; //Field offset: 0x3
		public bool apeHere; //Field offset: 0x4
		public float far; //Field offset: 0x8
		public float size; //Field offset: 0xC
		public bool jumping; //Field offset: 0x10
		public bool atAVein; //Field offset: 0x11
		public int ofKind; //Field offset: 0x14
		public int all; //Field offset: 0x18

	}

	public enum Sort : byte
	{
		Loose = null,
		Nugget = null,
		Pickaxe = null,
		Backpack = null,
		Prop = null,
		MonsterPick = null,
		OwnCount = null,
	}

	public enum Step : byte
	{
		Wait = null,
		Ask = null,
		Request = null,
		GiveUp = null,
	}

	public enum Why : byte
	{
		None = null,
		Grab = null,
		Spot = null,
		Cave = null,
	}

	private static NetworkRunner masterIn; //Field offset: 0x0
	private static NetworkRunner toldIn; //Field offset: 0x8
	private static PlayerRef masterNow; //Field offset: 0x10
	private static PlayerRef masterWas; //Field offset: 0x14
	private static float masterWasTill; //Field offset: 0x18
	private static readonly Dictionary<ValueTuple<PlayerRef, string>, int> told; //Field offset: 0x20
	private static float refusedToldAt; //Field offset: 0x28
	public GillaItem item; //Field offset: 0x68
	private PlayerRef _Holder; //Field offset: 0x70
	private PlayerRef _LastHolder; //Field offset: 0x74
	private NetworkBool _Gone; //Field offset: 0x78
	private float _GoneAt; //Field offset: 0x7C
	private float _Stirred; //Field offset: 0x80
	private int _Eats; //Field offset: 0x84
	private byte _EatenBy; //Field offset: 0x88
	private PlayerRef _PaidTo; //Field offset: 0x89
	private byte _InHand; //Field offset: 0x8D
	private Vector3 _InHandAt; //Field offset: 0x90
	private Quaternion _InHandTurn; //Field offset: 0x9C
	private PlayerRef _GivenTo; //Field offset: 0xAC
	private int _ProofNumber; //Field offset: 0xB0
	private NetworkString<_16> _ProofOf; //Field offset: 0xB4
	private int seenEats; //Field offset: 0xF8
	private float nextClaim; //Field offset: 0xFC
	private float knockCool; //Field offset: 0x100
	private float spawnedAt; //Field offset: 0x104
	private Vector3 lastAt; //Field offset: 0x108
	private Vector3 lastVelocity; //Field offset: 0x114
	private Vector3 bornAt; //Field offset: 0x120
	private bool wasLive; //Field offset: 0x12C
	private bool judgeDue; //Field offset: 0x12D
	private float heldSince; //Field offset: 0x130
	private bool heldOnBack; //Field offset: 0x134
	private PlayerRef givingTo; //Field offset: 0x135
	private int givenTick; //Field offset: 0x13C
	private int heldTick; //Field offset: 0x140
	private bool released; //Field offset: 0x144
	private float releasedAt; //Field offset: 0x148
	private bool mineWas; //Field offset: 0x14C
	private Why wantWhy; //Field offset: 0x14D
	private float wantSince; //Field offset: 0x150
	private float askedAt; //Field offset: 0x154
	private float nextRequest; //Field offset: 0x158
	private float noneSince; //Field offset: 0x15C
	private int asked; //Field offset: 0x160
	private PlayerRef seenBy; //Field offset: 0x164
	private PlayerRef seenHolder; //Field offset: 0x168
	private PlayerRef seenGiven; //Field offset: 0x16C
	private int seenTick; //Field offset: 0x170
	private PlayerRef takenFrom; //Field offset: 0x174
	private PlayerRef takenBy; //Field offset: 0x178
	private float takenJudgeAt; //Field offset: 0x17C
	private string proofKind; //Field offset: 0x180
	private bool proofFresh; //Field offset: 0x188
	private bool proofBuyerIs; //Field offset: 0x189
	private bool proofWaiting; //Field offset: 0x18A
	private bool proofKept; //Field offset: 0x18B
	private bool proofRefused; //Field offset: 0x18C
	private string proofBuyerSeen; //Field offset: 0x190
	private int proofNumberSeen; //Field offset: 0x198
	private float proofCame; //Field offset: 0x19C
	private NetworkTRSP trsp; //Field offset: 0x1A0

	private byte EatenBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int Eats
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool FreshDrop
	{
		 get { } //Length: 320
	}

	private PlayerRef GivenTo
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkBool Gone
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float GoneAt
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool GoneInRoom
	{
		 get { } //Length: 52
	}

	public PlayerRef HeldBy
	{
		 get { } //Length: 112
	}

	public bool HeldByOther
	{
		 get { } //Length: 200
	}

	public bool HeldLastByMe
	{
		 get { } //Length: 188
	}

	private PlayerRef Holder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool InAStash
	{
		 get { } //Length: 164
	}

	private byte InHand
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 InHandAt
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private Quaternion InHandTurn
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private PlayerRef LastHolder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	private PlayerRef PaidTo
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool PaysMe
	{
		 get { } //Length: 188
	}

	public string ProofBuyerNow
	{
		 get { } //Length: 184
	}

	private int ProofNumber
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int ProofNumberNow
	{
		 get { } //Length: 40
	}

	private NetworkString<_16> ProofOf
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	public bool ProofStanding
	{
		 get { } //Length: 52
	}

	private float Stirred
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public int Swallows
	{
		 get { } //Length: 40
	}

	public bool WasLive
	{
		 get { } //Length: 8
	}

	private static GillaItemNet() { }

	public GillaItemNet() { }

	private void Arrived() { }

	private void ArrivedProof(PlayerRef by, in Seen s) { }

	private void Asking() { }

	private static bool AtAVein(Vector3 at) { }

	private static int Bump(NetworkRunner runner, PlayerRef by, string reason) { }

	private bool Busy() { }

	public static bool CameNear(bool apeHere, float far, float size, bool jumping) { }

	public static bool Claims(bool forOther, float noneFor) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private void Count(PlayerRef by, out int all, out int ofKind) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	private byte get_EatenBy() { }

	private int get_Eats() { }

	public bool get_FreshDrop() { }

	private PlayerRef get_GivenTo() { }

	private NetworkBool get_Gone() { }

	private float get_GoneAt() { }

	public bool get_GoneInRoom() { }

	public PlayerRef get_HeldBy() { }

	public bool get_HeldByOther() { }

	public bool get_HeldLastByMe() { }

	private PlayerRef get_Holder() { }

	public bool get_InAStash() { }

	private byte get_InHand() { }

	private Vector3 get_InHandAt() { }

	private Quaternion get_InHandTurn() { }

	private PlayerRef get_LastHolder() { }

	public bool get_Live() { }

	private PlayerRef get_PaidTo() { }

	public bool get_PaysMe() { }

	public string get_ProofBuyerNow() { }

	private int get_ProofNumber() { }

	public int get_ProofNumberNow() { }

	private NetworkString<_16> get_ProofOf() { }

	public bool get_ProofStanding() { }

	private float get_Stirred() { }

	public int get_Swallows() { }

	public bool get_WasLive() { }

	private bool Give() { }

	public static bool Gives(in Asked a) { }

	private void Glue() { }

	private void GoneElsewhere() { }

	private static bool InRoom(NetworkRunner runner, PlayerRef p) { }

	public static Arrival Judge(in Seen s) { }

	private void JudgeArrival() { }

	private void JudgeTake() { }

	private void Knock() { }

	private bool LooseHere() { }

	public static bool MapsOwn(Sort sort) { }

	private static bool MasterLately(NetworkRunner runner, PlayerRef p) { }

	public static int MostOf(Sort sort) { }

	private Vector3 NetworkAt() { }

	public static Step Next(bool none, bool forOther, float noneFor, float wantedFor, float sinceAsk, int asked) { }

	private void Note() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool PromisedElsewhere() { }

	private PlayerRef ProofCulprit(string buyer) { }

	public void ProofRejudge() { }

	private void RefuseProof(PlayerRef by, string why) { }

	public static bool ReleaseDue(int ticksSincePromise, float looseFor) { }

	private bool ReleaseStuck() { }

	public void RemoveFromRoom() { }

	public override void Render() { }

	public void RPC_Ask(byte kind, RpcInfo info = null) { }

	protected static void RPC_Ask@Invoker3218868770(in RpcInvokeContext context) { }

	private void set_EatenBy(byte value) { }

	private void set_Eats(int value) { }

	private void set_GivenTo(PlayerRef value) { }

	private void set_Gone(NetworkBool value) { }

	private void set_GoneAt(float value) { }

	private void set_Holder(PlayerRef value) { }

	private void set_InHand(byte value) { }

	private void set_InHandAt(Vector3 value) { }

	private void set_InHandTurn(Quaternion value) { }

	private void set_LastHolder(PlayerRef value) { }

	private void set_PaidTo(PlayerRef value) { }

	private void set_ProofNumber(int value) { }

	private void set_ProofOf(NetworkString<_16> value) { }

	private void set_Stirred(float value) { }

	public void SetProof(int number, string playFabId) { }

	public static Sort SortOf(GameObject go, GillaItem item) { }

	public override void Spawned() { }

	private void StashedElsewhere() { }

	public bool StashedFor(PlayerRef player, int eats) { }

	public void StateAuthorityChanged() { }

	public void Swallowed(int recycler) { }

	private void Taken() { }

	public static bool TakenFrom(PlayerRef was, PlayerRef now, PlayerRef wasHolder, PlayerRef wasGivenTo, bool fresh) { }

	public static bool TakenFromMe(bool heldHere, bool letGo, bool takerKnown) { }

	public void TakeOver() { }

	private static void Tell(NetworkRunner runner, PlayerRef by, string reason, string what) { }

	public static bool TellsItem(bool mine, bool toSomeone, bool wantedHere) { }

	public void ThrownHere() { }

	internal bool TurnInHand(out Quaternion turn) { }

	private void Update() { }

	private void Want(Why why) { }

	private void Watch(PlayerRef now) { }

}

