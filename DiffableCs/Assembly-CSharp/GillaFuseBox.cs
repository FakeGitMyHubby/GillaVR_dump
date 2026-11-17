//Type is in global namespace

public class GillaFuseBox : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaFuse> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Hunt>b__44_0(GillaFuse f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass93_0
	{
		public GillaFriends <>4__this; //Field offset: 0x10
		public string function; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public string id; //Field offset: 0x28

		public <>c__DisplayClass93_0() { }

		internal void <Send>b__0(string json) { }

		internal void <Send>b__1(string why) { }

	}

	private enum Hunt_ : int
	{
		Make = null,
		Hold = null,
		None = null,
	}

	private static readonly int BaseColorId; //Field offset: 0x0
	private const float LieHigh = null; //Field offset: 0x0
	public const int Places = null; //Field offset: 0x0
	private const float Again = null; //Field offset: 0x0
	[CompilerGenerated]
	private static GillaFuseBox <Instance>k__BackingField; //Field offset: 0x8
	public GillaDoor door; //Field offset: 0x20
	[Tooltip("Where a fuse sits in each holder.")]
	public Transform[] seats; //Field offset: 0x28
	[Tooltip("A fuse in each holder, shown once yours is in (off till then).")]
	public GameObject[] seated; //Field offset: 0x30
	[Tooltip("Each holder's lamp: red empty, green with your fuse in.")]
	public Renderer[] lamps; //Field offset: 0x38
	[Tooltip("Green with both of yours in: the button's yours.")]
	public Renderer powerLamp; //Field offset: 0x40
	[Tooltip("The button's cap: green while it'll open the door for you, red otherwise.")]
	public Renderer buttonCap; //Field offset: 0x48
	[Tooltip("The button's face, where a hand presses it.")]
	public Transform press; //Field offset: 0x50
	[Tooltip("The fuse you carry (Gilla_Item_Fuse: a GillaItem with GillaFuse, no NetworkObject).")]
	public GameObject fusePrefab; //Field offset: 0x58
	[Tooltip("What `spots` are in (the base).")]
	public Transform spotsSpace; //Field offset: 0x60
	[Tooltip("Where your fuses may lie, in spotsSpace: each of yours at one of these, picked at random.")]
	public Vector3[] spots; //Field offset: 0x68
	[Tooltip("How near a holder (m) your fuse has to come, in your hand; and a hand to the button.")]
	public float reach; //Field offset: 0x70
	[Tooltip("How near a holder (m) your fuse has to come, in your hand; and a hand to the button.")]
	public float handReach; //Field offset: 0x74
	[Tooltip("How long the door stays open (s).")]
	public float stayOpen; //Field offset: 0x78
	public AudioClip seatSound; //Field offset: 0x80
	public AudioClip powerSound; //Field offset: 0x88
	public AudioClip acceptSound; //Field offset: 0x90
	public AudioClip denySound; //Field offset: 0x98
	public Color offColour; //Field offset: 0xA0
	public Color onColour; //Field offset: 0xB0
	private readonly List<GillaFuse> yours; //Field offset: 0xC0
	private readonly Dictionary<GillaFuse, int> spotOf; //Field offset: 0xC8
	private MaterialPropertyBlock block; //Field offset: 0xD0
	private readonly Dictionary<Renderer, int> shownColour; //Field offset: 0xD8
	private bool touching; //Field offset: 0xE0
	private float nextTry; //Field offset: 0xE4
	private float openSince; //Field offset: 0xE8
	private float nextMake; //Field offset: 0xEC

	public static GillaFuseBox Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public IReadOnlyList<GillaFuse> Yours
	{
		 get { } //Length: 8
	}

	private static GillaFuseBox() { }

	public GillaFuseBox() { }

	[CompilerGenerated]
	private bool <SomeoneInDoorway>g__In|50_0(Vector3 p, ref <>c__DisplayClass50_0 unnamed_param_1) { }

	private void Awake() { }

	private void Beep(AudioClip clip, float buzz) { }

	[CompilerGenerated]
	public static GillaFuseBox get_Instance() { }

	public IReadOnlyList<GillaFuse> get_Yours() { }

	private static bool HandAt(Player gt, Vector3 p, float within) { }

	private void Hunt() { }

	private static Hunt_ Hunting() { }

	private GillaFuse MakeFuse() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Refresh() { }

	[CompilerGenerated]
	private static void set_Instance(GillaFuseBox value) { }

	private void Show(Renderer r, bool on) { }

	private void ShutInTime() { }

	private bool SomeoneInDoorway() { }

	private void Start() { }

	private void TakeFuses() { }

	private void ThrowAway() { }

	private void Update() { }

}

