//Type is in global namespace

[NetworkBehaviourWeaved(289)]
public class GillaOreField : NetworkBehaviour
{
	public const int Most = null; //Field offset: 0x0
	private static readonly Single<GillaOreField> fields; //Field offset: 0x0
	private const int MostHit = null; //Field offset: 0x0
	private const float HitReach = null; //Field offset: 0x0
	private const float OnOre = null; //Field offset: 0x0
	private static float nextTry; //Field offset: 0x8
	[DefaultForProperty("Kinds", 0, 96)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[WeaverGenerated]
	private byte[] _Kinds; //Field offset: 0x68
	[DefaultForProperty("Damage", 96, 96)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[WeaverGenerated]
	private byte[] _Damage; //Field offset: 0x70
	[DefaultForProperty("Changed", 192, 96)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[WeaverGenerated]
	private float[] _Changed; //Field offset: 0x78
	[DefaultForProperty("Filled", 288, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Filled; //Field offset: 0x80
	private float[] ticks; //Field offset: 0x88
	private bool hadAuthority; //Field offset: 0x90

	[Capacity(96)]
	[Networked]
	[NetworkedWeavedArray(96, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Single, Fusion.MetaConstant1>))]
	[NetworkedWeaved(192, 96)]
	private NetworkArray<float> Changed
	{
		 get { } //Length: 204
	}

	public static GillaOreField Current
	{
		 get { } //Length: 120
	}

	[Capacity(96)]
	[Networked]
	[NetworkedWeavedArray(96, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	[NetworkedWeaved(96, 96)]
	private NetworkArray<byte> Damage
	{
		 get { } //Length: 204
	}

	[Networked]
	[NetworkedWeaved(288, 1)]
	private NetworkBool Filled
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(96)]
	[Networked]
	[NetworkedWeavedArray(96, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	[NetworkedWeaved(0, 96)]
	private NetworkArray<byte> Kinds
	{
		 get { } //Length: 204
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public float Now
	{
		 get { } //Length: 52
	}

	private float Stamp
	{
		 get { } //Length: 48
	}

	private static GillaOreField() { }

	public GillaOreField() { }

	[CompilerGenerated]
	private byte <FixedUpdateNetwork>b__35_0(int i) { }

	[CompilerGenerated]
	private byte <FixedUpdateNetwork>b__35_1(int i) { }

	public float ChangedAt(int i) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private void Count(int node, byte amount) { }

	public int DamageAt(int i) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	private NetworkArray<float> get_Changed() { }

	public static GillaOreField get_Current() { }

	private NetworkArray<byte> get_Damage() { }

	private NetworkBool get_Filled() { }

	private NetworkArray<byte> get_Kinds() { }

	public bool get_Live() { }

	public float get_Now() { }

	private float get_Stamp() { }

	public void Hit(int node, int amount, Vector3 at, Vector3 normal) { }

	public static void Keep(NetworkObject prefab) { }

	public byte KindAt(int i) { }

	private void Put(int node, byte kind) { }

	[Rpc(7, 7, InvokeLocal = False, Key = 3672582437)]
	public void RPC_Hit(byte node, byte amount, Vector3 at, Vector3 normal, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3672582437)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Hit@Invoker3672582437(in RpcInvokeContext context) { }

	private void set_Filled(NetworkBool value) { }

	public void SetForTest(int node, Kind kind) { }

	public override void Spawned() { }

}

