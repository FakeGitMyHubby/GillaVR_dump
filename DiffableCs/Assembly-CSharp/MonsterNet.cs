//Type is in global namespace

public class MonsterNet : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BoxCollider, bool> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Barred>b__8_0(BoxCollider b) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<MonsterNet> <>9__91_0; //Field offset: 0x8
		public static Func<MonsterNet, bool> <>9__93_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__114_0(NetworkRunner runner, NetworkObject o) { }

		internal bool <Counted>b__93_0(MonsterNet m) { }

		internal bool <Spawned>b__91_0(MonsterNet m) { }

	}

	private static readonly List<MonsterNet> spawned; //Field offset: 0x0
	public static readonly OnBeforeSpawned FromGame; //Field offset: 0x8
	public static float OwnerWait; //Field offset: 0x10
	private static int overMap; //Field offset: 0x14
	private static string overMapRoom; //Field offset: 0x18
	private static bool overMapTold; //Field offset: 0x20
	public MonsterBrain brain; //Field offset: 0x68
	private float _Speed; //Field offset: 0x70
	private float _Pace; //Field offset: 0x74
	private Vector3 _Look; //Field offset: 0x78
	private float _LookWeight; //Field offset: 0x84
	private PlayerRef _Victim; //Field offset: 0x88
	private int _Kills; //Field offset: 0x8C
	private NetworkBool _Chasing; //Field offset: 0x90
	private NetworkBool _Prying; //Field offset: 0x94
	private float _Climb; //Field offset: 0x98
	private NetworkBool _Dead; //Field offset: 0x9C
	private float _HealthLeft; //Field offset: 0xA0
	private float _SnareLeft; //Field offset: 0xA4
	private int _HurtsMade; //Field offset: 0xA8
	private PlayerRef _Prey; //Field offset: 0xAC
	private Vector4[] _Hurts; //Field offset: 0xB0
	private PlayerRef _ForOwner; //Field offset: 0xB8
	private int seenKills; //Field offset: 0xBC
	private int seenHurts; //Field offset: 0xC0
	private int quietUpTo; //Field offset: 0xC4
	private float nextClaim; //Field offset: 0xC8
	private float claimedAt; //Field offset: 0xCC
	private bool counted; //Field offset: 0xD0
	private bool fromGame; //Field offset: 0xD1
	private bool judgeHere; //Field offset: 0xD2
	private bool <RefusedHere>k__BackingField; //Field offset: 0xD3
	private float ownerAskedAt; //Field offset: 0xD4
	private float nextOwnerLook; //Field offset: 0xD8

	public bool CanSay
	{
		 get { } //Length: 48
	}

	private NetworkBool Chasing
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float Climb
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkBool Dead
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public PlayerRef ForOwner
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float HealthLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkArray<Vector4> Hurts
	{
		 get { } //Length: 204
	}

	private int HurtsMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool IsAuthority
	{
		 get { } //Length: 56
	}

	private int Kills
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	private Vector3 Look
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private float LookWeight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float Pace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private PlayerRef Prey
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkBool Prying
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool RefusedHere
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private float SnareLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float Speed
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private PlayerRef Victim
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static MonsterNet() { }

	public MonsterNet() { }

	private void CatchUp() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private bool Counted() { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	private bool ForAnOwner(PlayerRef master) { }

	private static void ForgetSpawned() { }

	public static OnBeforeSpawned ForOwnerOf(PlayerRef owner) { }

	public bool get_CanSay() { }

	private NetworkBool get_Chasing() { }

	private float get_Climb() { }

	private NetworkBool get_Dead() { }

	public PlayerRef get_ForOwner() { }

	private float get_HealthLeft() { }

	private NetworkArray<Vector4> get_Hurts() { }

	private int get_HurtsMade() { }

	public bool get_IsAuthority() { }

	private int get_Kills() { }

	public bool get_Live() { }

	private Vector3 get_Look() { }

	private float get_LookWeight() { }

	private float get_Pace() { }

	private PlayerRef get_Prey() { }

	private NetworkBool get_Prying() { }

	public bool get_RefusedHere() { }

	private float get_SnareLeft() { }

	private float get_Speed() { }

	private PlayerRef get_Victim() { }

	private static bool InRoom(NetworkRunner runner, PlayerRef p) { }

	private bool JudgeHere() { }

	public void KillStarted(PlayerRef victim) { }

	private bool MapHasRoom() { }

	private bool MapShortOf() { }

	private void MasterOverMap(PlayerRef master) { }

	private int OwnedFor(PlayerRef who) { }

	public override void Render() { }

	public void RPC_Caught(RpcInfo info = null) { }

	protected static void RPC_Caught@Invoker1553443366(in RpcInvokeContext context) { }

	public void Say(Vector4 said) { }

	private void set_Chasing(NetworkBool value) { }

	private void set_Climb(float value) { }

	private void set_Dead(NetworkBool value) { }

	public void set_ForOwner(PlayerRef value) { }

	private void set_HealthLeft(float value) { }

	private void set_HurtsMade(int value) { }

	private void set_Kills(int value) { }

	private void set_Look(Vector3 value) { }

	private void set_LookWeight(float value) { }

	private void set_Pace(float value) { }

	private void set_Prey(PlayerRef value) { }

	private void set_Prying(NetworkBool value) { }

	private void set_RefusedHere(bool value) { }

	private void set_SnareLeft(float value) { }

	private void set_Speed(float value) { }

	private void set_Victim(PlayerRef value) { }

	public static bool ShortOfKind(int spots, int alive, bool backLater) { }

	public override void Spawned() { }

	public static void SpawnFor(NetworkRunner runner, PlayerRef owner, int index, Vector3 feet, Quaternion facing) { }

}

