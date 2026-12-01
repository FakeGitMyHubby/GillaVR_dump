//Type is in global namespace

public class GillaOreField : NetworkBehaviour
{
	private static readonly Single<GillaOreField> fields; //Field offset: 0x0
	private static float nextTry; //Field offset: 0x8
	private int[] _Places; //Field offset: 0x68
	private NetworkBool _Filled; //Field offset: 0x70
	private float[] ticks; //Field offset: 0x78
	private bool hadAuthority; //Field offset: 0x80

	public static GillaOreField Current
	{
		 get { } //Length: 120
	}

	private NetworkBool Filled
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public float Now
	{
		 get { } //Length: 52
	}

	private NetworkArray<int> Places
	{
		 get { } //Length: 204
	}

	private int Stamp
	{
		 get { } //Length: 48
	}

	private static GillaOreField() { }

	public GillaOreField() { }

	private byte <FixedUpdateNetwork>b__37_0(int i) { }

	private byte <FixedUpdateNetwork>b__37_1(int i) { }

	public float ChangedAt(int i) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private void Count(int node, byte amount) { }

	public int DamageAt(int i) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public override void FixedUpdateNetwork() { }

	private static void Forget() { }

	public static GillaOreField get_Current() { }

	private NetworkBool get_Filled() { }

	public bool get_Live() { }

	public float get_Now() { }

	private NetworkArray<int> get_Places() { }

	private int get_Stamp() { }

	public void Hit(int node, int amount, Vector3 at, Vector3 normal) { }

	public static void Keep(NetworkObject prefab) { }

	public byte KindAt(int i) { }

	private static int Pack(int kind, int damage, int stamp) { }

	private void Put(int node, byte kind) { }

	public void RPC_Hit(ushort node, byte amount, Vector3 at, Vector3 normal, RpcInfo info = null) { }

	protected static void RPC_Hit@Invoker1564098122(in RpcInvokeContext context) { }

	private void set_Filled(NetworkBool value) { }

	public void SetForTest(int node, Kind kind) { }

	public override void Spawned() { }

}

