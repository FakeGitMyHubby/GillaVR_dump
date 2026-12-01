//Type is in global namespace

public class GillaFuseBox : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaFuse> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Hunt>b__44_0(GillaFuse f) { }

	}

	private sealed class <>c__DisplayClass87_1
	{
		public Friend f; //Field offset: 0x10

		public <>c__DisplayClass87_1() { }

		internal bool <Take>b__1(Friend q) { }

		internal bool <Take>b__2(Person q) { }

	}

	private enum Hunt_ : int
	{
		Make = null,
		Hold = null,
		None = null,
	}

	private static readonly int BaseColorId; //Field offset: 0x0
	private static GillaFuseBox <Instance>k__BackingField; //Field offset: 0x8
	public GillaDoor door; //Field offset: 0x20
	public Transform[] seats; //Field offset: 0x28
	public GameObject[] seated; //Field offset: 0x30
	public Renderer[] lamps; //Field offset: 0x38
	public Renderer powerLamp; //Field offset: 0x40
	public Renderer buttonCap; //Field offset: 0x48
	public Transform press; //Field offset: 0x50
	public GameObject fusePrefab; //Field offset: 0x58
	public Transform spotsSpace; //Field offset: 0x60
	public Vector3[] spots; //Field offset: 0x68
	public float reach; //Field offset: 0x70
	public float handReach; //Field offset: 0x74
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
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public IReadOnlyList<GillaFuse> Yours
	{
		 get { } //Length: 8
	}

	private static GillaFuseBox() { }

	public GillaFuseBox() { }

	private bool <SomeoneInDoorway>g__In|50_0(Vector3 p, ref <>c__DisplayClass50_0 unnamed_param_1) { }

	private void Awake() { }

	private void Beep(AudioClip clip, float buzz) { }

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

	private static void set_Instance(GillaFuseBox value) { }

	private void Show(Renderer r, bool on) { }

	private void ShutInTime() { }

	private bool SomeoneInDoorway() { }

	private void Start() { }

	private void TakeFuses() { }

	private void ThrowAway() { }

	private void Update() { }

}

