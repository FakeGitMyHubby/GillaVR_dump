//Type is in global namespace

[NetworkBehaviourWeaved(80)]
public class MonsterNet : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BoxCollider, bool> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Barred>b__8_0(BoxCollider b) { }

	}

	private const float ClaimFor = null; //Field offset: 0x0
	private static readonly List<MonsterNet> spawned; //Field offset: 0x0
	private const int MostEach = null; //Field offset: 0x0
	private const int MostHurts = null; //Field offset: 0x0
	public static readonly OnBeforeSpawned FromGame; //Field offset: 0x8
	public MonsterBrain brain; //Field offset: 0x68
	[DefaultForProperty("Speed", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Speed; //Field offset: 0x70
	[DefaultForProperty("Pace", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Pace; //Field offset: 0x74
	[DefaultForProperty("Look", 2, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _Look; //Field offset: 0x78
	[DefaultForProperty("LookWeight", 5, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _LookWeight; //Field offset: 0x84
	[DefaultForProperty("Victim", 6, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _Victim; //Field offset: 0x88
	[DefaultForProperty("Kills", 7, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _Kills; //Field offset: 0x8C
	[DefaultForProperty("Chasing", 8, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Chasing; //Field offset: 0x90
	[DefaultForProperty("Prying", 9, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Prying; //Field offset: 0x94
	[DefaultForProperty("Climb", 10, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Climb; //Field offset: 0x98
	[DefaultForProperty("Dead", 11, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Dead; //Field offset: 0x9C
	[DefaultForProperty("HealthLeft", 12, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _HealthLeft; //Field offset: 0xA0
	[DefaultForProperty("SnareLeft", 13, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _SnareLeft; //Field offset: 0xA4
	[DefaultForProperty("HurtsMade", 14, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _HurtsMade; //Field offset: 0xA8
	[DefaultForProperty("Prey", 15, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _Prey; //Field offset: 0xAC
	[DefaultForProperty("Hurts", 16, 64)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4[] _Hurts; //Field offset: 0xB0
	private int seenKills; //Field offset: 0xB8
	private int seenHurts; //Field offset: 0xBC
	private int quietUpTo; //Field offset: 0xC0
	private float nextClaim; //Field offset: 0xC4
	private float claimedAt; //Field offset: 0xC8
	private bool counted; //Field offset: 0xCC
	private bool fromGame; //Field offset: 0xCD

	public bool CanSay
	{
		 get { } //Length: 48
	}

	[Networked]
	[NetworkedWeaved(8, 1)]
	private NetworkBool Chasing
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(10, 1)]
	private float Climb
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(11, 1)]
	private NetworkBool Dead
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(12, 1)]
	private float HealthLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(16)]
	[Networked]
	[NetworkedWeavedArray(16, 4, typeof(Fusion.ElementReaderWriterUnmanaged`2<UnityEngine.Vector4, Fusion.MetaConstant4>))]
	[NetworkedWeaved(16, 64)]
	private NetworkArray<Vector4> Hurts
	{
		 get { } //Length: 204
	}

	[Networked]
	[NetworkedWeaved(14, 1)]
	private int HurtsMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool IsAuthority
	{
		 get { } //Length: 56
	}

	[Networked]
	[NetworkedWeaved(7, 1)]
	private int Kills
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	[Networked]
	[NetworkedWeaved(2, 3)]
	private Vector3 Look
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(5, 1)]
	private float LookWeight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	private float Pace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(15, 1)]
	private PlayerRef Prey
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(9, 1)]
	private NetworkBool Prying
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(13, 1)]
	private float SnareLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private float Speed
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(6, 1)]
	private PlayerRef Victim
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static MonsterNet() { }

	public MonsterNet() { }

	private void CatchUp() { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private bool Counted() { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetSpawned() { }

	public bool get_CanSay() { }

	private NetworkBool get_Chasing() { }

	private float get_Climb() { }

	private NetworkBool get_Dead() { }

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

	private float get_SnareLeft() { }

	private float get_Speed() { }

	private PlayerRef get_Victim() { }

	public void KillStarted(PlayerRef victim) { }

	public override void Render() { }

	[Rpc(7, 1, Key = 1553443366)]
	public void RPC_Caught(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1553443366)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Caught@Invoker1553443366(in RpcInvokeContext context) { }

	public void Say(Vector4 said) { }

	private void set_Chasing(NetworkBool value) { }

	private void set_Climb(float value) { }

	private void set_Dead(NetworkBool value) { }

	private void set_HealthLeft(float value) { }

	private void set_HurtsMade(int value) { }

	private void set_Kills(int value) { }

	private void set_Look(Vector3 value) { }

	private void set_LookWeight(float value) { }

	private void set_Pace(float value) { }

	private void set_Prey(PlayerRef value) { }

	private void set_Prying(NetworkBool value) { }

	private void set_SnareLeft(float value) { }

	private void set_Speed(float value) { }

	private void set_Victim(PlayerRef value) { }

	public override void Spawned() { }

}

