//Type is in global namespace

public class GillaBearTrap : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaBearTrap, bool> <>9__70_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Spawned>b__70_0(GillaBearTrap t) { }

	}

	private sealed class <>c__DisplayClass50_0
	{
		public GillaBanHammer <>4__this; //Field offset: 0x10
		public string who; //Field offset: 0x18
		public NetworkApe cornerStripe; //Field offset: 0x20
		public string gapDot; //Field offset: 0x28
		public string id; //Field offset: 0x30

		public <>c__DisplayClass50_0() { }

		internal void <QueueDial>b__0(bool ring, string ring) { }

	}

	public static readonly List<GillaBearTrap> All; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	public Transform jawL; //Field offset: 0x70
	public Transform jawR; //Field offset: 0x78
	public Transform springL; //Field offset: 0x80
	public Transform springR; //Field offset: 0x88
	public Transform pan; //Field offset: 0x90
	public Transform dog; //Field offset: 0x98
	public Vector3 jawAxisL; //Field offset: 0xA0
	public Vector3 jawAxisR; //Field offset: 0xAC
	public float jawAngleL; //Field offset: 0xB8
	public float jawAngleR; //Field offset: 0xBC
	public Vector3 springAxisL; //Field offset: 0xC0
	public Vector3 springAxisR; //Field offset: 0xCC
	public float springAngleL; //Field offset: 0xD8
	public float springAngleR; //Field offset: 0xDC
	public float panDip; //Field offset: 0xE0
	public Vector3 dogAxis; //Field offset: 0xE4
	public float dogThrown; //Field offset: 0xF0
	public float dogRests; //Field offset: 0xF4
	public float jawReach; //Field offset: 0xF8
	public float panReach; //Field offset: 0xFC
	public float holds; //Field offset: 0x100
	public float setAfter; //Field offset: 0x104
	public float lasts; //Field offset: 0x108
	public AudioClip[] setSounds; //Field offset: 0x110
	public AudioClip[] snapSounds; //Field offset: 0x118
	public AudioClip[] biteSounds; //Field offset: 0x120
	public AudioClip[] rattleSounds; //Field offset: 0x128
	private byte _State; //Field offset: 0x130
	private byte stateHere; //Field offset: 0x131
	private byte shown; //Field offset: 0x132
	private bool sprung; //Field offset: 0x133
	private bool youAreOn; //Field offset: 0x134
	private bool handWasOn; //Field offset: 0x135
	private bool unheard; //Field offset: 0x136
	private float stillFor; //Field offset: 0x138
	private float shutT; //Field offset: 0x13C
	private float sprungAtHere; //Field offset: 0x140
	private float heldTill; //Field offset: 0x144
	private float nextRattle; //Field offset: 0x148
	private Vector3 restAt; //Field offset: 0x14C
	private float restFor; //Field offset: 0x158
	private Quaternion openL; //Field offset: 0x15C
	private Quaternion openR; //Field offset: 0x16C
	private Quaternion openSL; //Field offset: 0x17C
	private Quaternion openSR; //Field offset: 0x18C
	private Quaternion openDog; //Field offset: 0x19C
	private Vector3 panAt; //Field offset: 0x1AC
	private Vector3 holdsAt; //Field offset: 0x1B8

	private bool Live
	{
		 get { } //Length: 228
	}

	private byte Now
	{
		 get { } //Length: 40
	}

	public bool Spent
	{
		 get { } //Length: 52
	}

	private byte State
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaBearTrap() { }

	public GillaBearTrap() { }

	private void Awake() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private bool get_Live() { }

	private byte get_Now() { }

	public bool get_Spent() { }

	private byte get_State() { }

	private void Goes() { }

	private bool HandOn(Vector3 mouth) { }

	private void Looks() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static bool Over(Vector3 p, Vector3 mouth, float reach, float upTo) { }

	private void Pose(float k) { }

	private void PoseDog(float t) { }

	private void Rattles() { }

	public void RPC_Sprung(Vector3 at, NetworkBool flesh, RpcInfo info = null) { }

	protected static void RPC_Sprung@Invoker3122533263(in RpcInvokeContext context) { }

	private void set_State(byte value) { }

	private void Sets() { }

	private void Settles() { }

	private void Shows() { }

	private void Shuts() { }

	public override void Spawned() { }

	private void Sprung(Vector3 at, bool flesh) { }

	private void Update() { }

	private bool YouAreOn(Vector3 mouth) { }

}

