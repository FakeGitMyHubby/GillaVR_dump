//Type is in global namespace

public class GillaCaveWater : MonoBehaviour
{
	private sealed class <>c__DisplayClass30_0
	{
		public int sending; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal void <Save>b__0(UpdateUserDataResult _) { }

	}

	public struct Water
	{
		public string name; //Field offset: 0x0
		public Vector3 min; //Field offset: 0x8
		public Vector3 max; //Field offset: 0x14
		public Color colour; //Field offset: 0x20

	}

	private static int <Splashed>k__BackingField; //Field offset: 0x0
	private static int <Rippled>k__BackingField; //Field offset: 0x4
	private static int <Stroked>k__BackingField; //Field offset: 0x8
	private static int <Buzzed>k__BackingField; //Field offset: 0xC
	public static readonly List<NetworkApe> TestOthers; //Field offset: 0x10
	private static float <SentBackAt>k__BackingField; //Field offset: 0x18
	private static float <SprungAt>k__BackingField; //Field offset: 0x1C
	private static bool <InWater>k__BackingField; //Field offset: 0x20
	private static Texture2D openWater; //Field offset: 0x28
	private static readonly List<GillaCaveWater> all; //Field offset: 0x30
	public Water[] water; //Field offset: 0x20
	public Bounds[] keepOut; //Field offset: 0x28
	public int level; //Field offset: 0x30
	public Vector3 back; //Field offset: 0x34
	public Vector3 backFacing; //Field offset: 0x40
	public Bounds[] springs; //Field offset: 0x50
	public float drag; //Field offset: 0x58
	public float dragFast; //Field offset: 0x5C
	public float settle; //Field offset: 0x60
	public float stroke; //Field offset: 0x64
	public float strokeFrom; //Field offset: 0x68
	public float swimMost; //Field offset: 0x6C
	public float floatAt; //Field offset: 0x70
	public float lift; //Field offset: 0x74
	public Color murk; //Field offset: 0x78
	public float murkDensity; //Field offset: 0x88
	public Color tint; //Field offset: 0x8C
	public Material speckMaterial; //Field offset: 0xA0
	public Color speckColour; //Field offset: 0xA8
	public Color bubbleColour; //Field offset: 0xB8
	public AudioClip[] splashSounds; //Field offset: 0xC8
	public AudioClip[] dipSounds; //Field offset: 0xD0
	public Mesh splashBall; //Field offset: 0xD8
	public Mesh splashDrop; //Field offset: 0xE0
	public Material splashMaterial; //Field offset: 0xE8
	public Color splashColour; //Field offset: 0xF0
	public AudioClip[] strokeSounds; //Field offset: 0x100
	public Vector3[] pours; //Field offset: 0x108
	private bool <HeadUnder>k__BackingField; //Field offset: 0x110
	private bool <Swimming>k__BackingField; //Field offset: 0x111
	private readonly bool[] wasIn; //Field offset: 0x118
	private readonly Vector3[] lastRel; //Field offset: 0x120
	private readonly bool[] hadRel; //Field offset: 0x128
	private float sentAt; //Field offset: 0x130
	private Rigidbody body; //Field offset: 0x138
	private Renderer veil; //Field offset: 0x140
	private Material veilMat; //Field offset: 0x148
	private AudioLowPassFilter muffle; //Field offset: 0x150
	private ParticleSystem specks; //Field offset: 0x158
	private ParticleSystem bubbles; //Field offset: 0x160
	private Air under; //Field offset: 0x168
	private float letInNoted; //Field offset: 0x1D0
	private readonly Vector3[] lastHand; //Field offset: 0x1D8
	private readonly bool[] hadHand; //Field offset: 0x1E0
	private readonly float[] lastTop; //Field offset: 0x1E8
	private readonly int[] lastIn; //Field offset: 0x1F0
	private readonly float[] nextBuzz; //Field offset: 0x1F8
	private readonly float[] nextSwish; //Field offset: 0x200
	private readonly float[] nextRing; //Field offset: 0x208
	private float nextWake; //Field offset: 0x210
	private float nextPour; //Field offset: 0x214
	private ParticleSystem splashBalls; //Field offset: 0x218
	private ParticleSystem splashDrops; //Field offset: 0x220
	private bool splashTried; //Field offset: 0x228
	private readonly Dictionary<NetworkApe, Other> others; //Field offset: 0x230

	public static int Buzzed
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public bool HeadUnder
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static bool InWater
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static Texture2D OpenWater
	{
		 get { } //Length: 544
	}

	public static int Rippled
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static float SentBackAt
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public static int Splashed
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static float SprungAt
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public static int Stroked
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public bool Swimming
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaCaveWater() { }

	public GillaCaveWater() { }

	private void Awake() { }

	private static void Burst(ParticleSystem ps, Vector3 at, float strength, int count, float small, float big, Color colour, float size = null) { }

	private static void Buzz(XRNode hand, float strength, float seconds) { }

	private ParticleSystem Drift(string name, Transform head, Color colour, MinMaxCurve life, MinMaxCurve speed, MinMaxCurve size, int most, float rate, float radius, float gravity) { }

	private static void Forget() { }

	public static int get_Buzzed() { }

	public bool get_HeadUnder() { }

	public static bool get_InWater() { }

	public static Texture2D get_OpenWater() { }

	public static int get_Rippled() { }

	public static float get_SentBackAt() { }

	public static int get_Splashed() { }

	public static float get_SprungAt() { }

	public static int get_Stroked() { }

	public bool get_Swimming() { }

	private void HandIn(int i, Vector3 at, Vector3 vel, float top, int w) { }

	private void HandOut(int i, Vector3 at, Vector3 vel) { }

	private Vector3 HandVelocity(int i, Vector3 at, float dt) { }

	public bool InSpring(Vector3 world) { }

	private bool KeptOut(Vector3 p) { }

	private void LateUpdate() { }

	private static bool LetInAtTheDesk() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OtherHand(Other o, Vector3 at, Vector3 vel, Vector3 headVel, bool wet, bool wasWet, float top, int w) { }

	public static bool Over(Vector3 p, float above) { }

	private void Pour(Vector3 head) { }

	private static void Ripple(Vector3 at, float strength, bool count = null) { }

	private static void set_Buzzed(int value) { }

	private void set_HeadUnder(bool value) { }

	private static void set_InWater(bool value) { }

	private static void set_Rippled(int value) { }

	private static void set_SentBackAt(float value) { }

	private static void set_Splashed(int value) { }

	private static void set_SprungAt(float value) { }

	private static void set_Stroked(int value) { }

	private void set_Swimming(bool value) { }

	private void Specks(bool on, Transform head) { }

	private void Splash(Vector3 at, float strength, int w, bool count = null, float size = null) { }

	private bool SplashReady() { }

	private ParticleSystem SplashSystem(string name, Mesh mesh) { }

	private float Stroke(int i, Vector3 at, Vector3 palm, bool wet, Vector3 player, float dt, ref Vector3 v) { }

	private void StrokeFelt(int i, Vector3 at, float push, float top, int w) { }

	private void Surface() { }

	private void Veil(bool on, Transform head) { }

	private void Wake(Vector3 head, float top, Vector3 v) { }

	private void Watch(NetworkApe a, Vector3 you, float dt) { }

	private void WatchOthers(Vector3 you, float dt) { }

	private int WaterAt(Vector3 p, float below, out float top) { }

	public bool WaveArea(Vector3 eye, out Vector4 rect) { }

	public static bool Wet(Vector3 p, float below) { }

	public static bool Wet(Vector3 p, float below, out float top) { }

}

