//Type is in global namespace

public class GillaLiftCar : MonoBehaviour
{
	private sealed class <>c__DisplayClass82_0
	{
		public GillaLeaderboard <>4__this; //Field offset: 0x10
		public Row who; //Field offset: 0x18
		public string comment; //Field offset: 0x48

		public <>c__DisplayClass82_0() { }

		internal void <SendWithVoice>b__0(bool ok, string why) { }

	}

	public static float RodeAt; //Field offset: 0x0
	private static bool <Carrying>k__BackingField; //Field offset: 0x4
	private static readonly Vector3 Far; //Field offset: 0x8
	private static readonly XRNode[] Hands; //Field offset: 0x18
	public Vector3[] path; //Field offset: 0x20
	public float[] yaw; //Field offset: 0x28
	public float[] limit; //Field offset: 0x30
	public int[] stops; //Field offset: 0x38
	public float stopFor; //Field offset: 0x40
	public float accel; //Field offset: 0x44
	public float hiddenFrom; //Field offset: 0x48
	public float hiddenTo; //Field offset: 0x4C
	public GillaElevator bottom; //Field offset: 0x50
	public GillaElevator top; //Field offset: 0x58
	public Vector3 insideCentre; //Field offset: 0x60
	public Vector3 insideSize; //Field offset: 0x6C
	public Transform frontDoor; //Field offset: 0x78
	public Transform sideDoor; //Field offset: 0x80
	public float doorRise; //Field offset: 0x88
	public float doorTime; //Field offset: 0x8C
	public Light rideLight; //Field offset: 0x90
	public float rideBright; //Field offset: 0x98
	public float standingBright; //Field offset: 0x9C
	public float nearFor; //Field offset: 0xA0
	public AudioSource motor; //Field offset: 0xA8
	public AudioSource clunk; //Field offset: 0xB0
	public float boardFor; //Field offset: 0xB8
	public float backAfter; //Field offset: 0xBC
	public float nearBottom; //Field offset: 0xC0
	private State state; //Field offset: 0xC4
	private float s; //Field offset: 0xC8
	private float v; //Field offset: 0xCC
	private float L; //Field offset: 0xD0
	private float shut; //Field offset: 0xD4
	private float facingNow; //Field offset: 0xD8
	private float[] along; //Field offset: 0xE0
	private float[] fastest; //Field offset: 0xE8
	private float[] heading; //Field offset: 0xF0
	private Vector3[] way; //Field offset: 0xF8
	private float boardedAt; //Field offset: 0x100
	private float openAt; //Field offset: 0x104
	private float holdUntil; //Field offset: 0x108
	private float departedAt; //Field offset: 0x10C
	private float arrivedAt; //Field offset: 0x110
	private float pausedUntil; //Field offset: 0x114
	private float lastRider; //Field offset: 0x118
	private float glow; //Field offset: 0x11C
	private float doorWas; //Field offset: 0x120
	private float riderAt; //Field offset: 0x124
	private int doorWay; //Field offset: 0x128
	private int litBottom; //Field offset: 0x12C
	private int litTop; //Field offset: 0x130
	private bool near; //Field offset: 0x134
	private Vector3 lo; //Field offset: 0x138
	private Vector3 hi; //Field offset: 0x144
	private readonly Dictionary<Transform, ValueTuple<Vector3, float>> doors; //Field offset: 0x150

	public float Along
	{
		 get { } //Length: 8
	}

	public bool AtBottom
	{
		 get { } //Length: 16
	}

	public bool AtTop
	{
		 get { } //Length: 16
	}

	public static bool Carrying
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public string Doing
	{
		 get { } //Length: 104
	}

	public float DoorsOpen
	{
		 get { } //Length: 16
	}

	public float Length
	{
		 get { } //Length: 8
	}

	public bool Riding
	{
		 get { } //Length: 16
	}

	private static GillaLiftCar() { }

	public GillaLiftCar() { }

	private void Arrive(float now, bool you) { }

	private void AtTheBottom(float now, float dt, bool youIn, bool othersIn) { }

	private void AtTheTop(float now, float dt, Vector3 head, bool anyoneIn, bool youIn) { }

	private void Awake() { }

	private void Back(float now, float dt) { }

	private static void Buzz(float strength, float seconds) { }

	private void Clunk(float volume) { }

	private void Door(Transform d, float open) { }

	private void Doors(float toward, float dt) { }

	private float FastestAt(float at) { }

	private void Follow(float now, float dt, Vector3 head, bool youIn, bool othersIn) { }

	private static void Forget() { }

	public float get_Along() { }

	public bool get_AtBottom() { }

	public bool get_AtTop() { }

	public static bool get_Carrying() { }

	public string get_Doing() { }

	public float get_DoorsOpen() { }

	public float get_Length() { }

	public bool get_Riding() { }

	private void Go(float dir, float now, float dt, Player rider) { }

	private bool In(Vector3 p, float grace) { }

	private void Lit(GillaElevator at, ref int shown) { }

	private void Measure() { }

	private bool NearBottom(Vector3 head) { }

	private void OnDisable() { }

	private float OnWay(Vector3 p) { }

	private bool Others() { }

	private void Place(float at) { }

	private Vector3 PointAt(float at, out float facing) { }

	private int Seg(float at) { }

	private static void set_Carrying(bool value) { }

	private void Show(float dt) { }

	private void Take(Player gt, Vector3 was, float wasYaw) { }

	private void Update() { }

}

