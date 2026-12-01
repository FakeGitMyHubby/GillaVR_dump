//Type is in global namespace

public class GillaMinePick : NetworkBehaviour
{
	public GillaItem item; //Field offset: 0x68
	public int hitsPerOre; //Field offset: 0x70
	public Vector3 headMiddle; //Field offset: 0x74
	public Vector3 tip; //Field offset: 0x80
	public Vector3 edge; //Field offset: 0x8C
	public Vector3 balance; //Field offset: 0x98
	public float strikeSpeed; //Field offset: 0xA4
	public float clangSpeed; //Field offset: 0xA8
	public float headReach; //Field offset: 0xAC
	public bool sparks; //Field offset: 0xB0
	public AudioClip[] stoneSounds; //Field offset: 0xB8
	public AudioClip[] metalSounds; //Field offset: 0xC0
	public float loudness; //Field offset: 0xC8
	private Vector3 wasTip; //Field offset: 0xCC
	private Vector3 wasEdge; //Field offset: 0xD8
	private Vector3 swung; //Field offset: 0xE4
	private float swungAt; //Field offset: 0xF0
	private float clangAt; //Field offset: 0xF4
	private bool started; //Field offset: 0xF8
	private readonly Holder holder; //Field offset: 0x100

	private bool Live
	{
		 get { } //Length: 228
	}

	public int MiningDamage
	{
		 get { } //Length: 212
	}

	public float Swing
	{
		 get { } //Length: 120
	}

	public GillaMinePick() { }

	private void Awake() { }

	private void Buzz(float strength, float seconds) { }

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private bool get_Live() { }

	public int get_MiningDamage() { }

	public float get_Swing() { }

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	public void Hit(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private void LateUpdate() { }

	private static float Off(Vector3 p, Vector3 a, Vector3 b) { }

	public bool OnHead(Vector3 at) { }

	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = null) { }

	protected static void RPC_Clang@Invoker612542847(in RpcInvokeContext context) { }

}

