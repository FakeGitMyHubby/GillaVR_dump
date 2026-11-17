//Type is in global namespace

public class GillaBackroomsSwitch : MonoBehaviour
{
	[CompilerGenerated]
	private static GillaBackroomsSwitch <Instance>k__BackingField; //Field offset: 0x0
	public static bool Held; //Field offset: 0x8
	public static bool ForMonster; //Field offset: 0x9
	[Tooltip("What's switched, nearest the hole first.")]
	public GameObject[] parts; //Field offset: 0x20
	[Tooltip("All of it, and the hole, world: you're down there.")]
	public Bounds below; //Field offset: 0x28
	[Tooltip("Inside below's box but not the backrooms, world: the base's cave under the dig site (GillaCaveSwitch), which doesn't switch them on.")]
	public Bounds[] notBelow; //Field offset: 0x40
	[Tooltip("The locked room and its doorway, world.")]
	public Bounds room; //Field offset: 0x48
	[Tooltip("In front of the door, world: they're on from here while it's open.")]
	public Bounds store; //Field offset: 0x60
	public GillaDoor door; //Field offset: 0x78
	[Tooltip("How many parts a frame.")]
	public int perFrame; //Field offset: 0x80
	[Tooltip("Seconds after you've gone before they go off.")]
	public float offAfter; //Field offset: 0x84
	private int on; //Field offset: 0x88
	private float wantedAt; //Field offset: 0x8C

	public bool AllOff
	{
		 get { } //Length: 16
	}

	public bool AllOn
	{
		 get { } //Length: 36
	}

	public static GillaBackroomsSwitch Instance
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public GillaBackroomsSwitch() { }

	private void All(bool state) { }

	private void Awake() { }

	private bool Elsewhere(Vector3 at) { }

	private static Vector3 Eyes() { }

	public bool get_AllOff() { }

	public bool get_AllOn() { }

	[CompilerGenerated]
	public static GillaBackroomsSwitch get_Instance() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public static bool OnYourSide(Vector3 at) { }

	public static void Prepare(Vector3 at) { }

	public static bool SameSide(Vector3 a, Vector3 b) { }

	[CompilerGenerated]
	private static void set_Instance(GillaBackroomsSwitch value) { }

	private void Start() { }

	public bool Wanted(Vector3 at) { }

}

