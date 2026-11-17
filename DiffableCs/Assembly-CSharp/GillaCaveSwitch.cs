//Type is in global namespace

public class GillaCaveSwitch : MonoBehaviour
{
	[CompilerGenerated]
	private static GillaCaveSwitch <Instance>k__BackingField; //Field offset: 0x0
	public static bool Held; //Field offset: 0x8
	[Tooltip("What's switched, nearest the way in first.")]
	public GameObject[] parts; //Field offset: 0x20
	[Tooltip("The main part of it, world: you're down there.")]
	public Bounds below; //Field offset: 0x28
	[Tooltip("Its other parts (the loft's corner, the way in), world.")]
	public Bounds[] belowToo; //Field offset: 0x40
	[Tooltip("The dig site and its doorway, world.")]
	public Bounds room; //Field offset: 0x48
	[Tooltip("In front of the door, world: it's on from here while the door's open.")]
	public Bounds front; //Field offset: 0x60
	public GillaDoor door; //Field offset: 0x78
	[Tooltip("How many parts a frame.")]
	public int perFrame; //Field offset: 0x80
	[Tooltip("Seconds after you've gone before it goes off.")]
	public float offAfter; //Field offset: 0x84
	[Tooltip("The cave's ore on the network (Assets/Gilla/Network/Gilla_OreField.prefab): the room's master client makes it, here, wherever they are (GillaOreField.Keep).")]
	public NetworkObject oreField; //Field offset: 0x88
	private int on; //Field offset: 0x90
	private float wantedAt; //Field offset: 0x94

	public bool AllOff
	{
		 get { } //Length: 16
	}

	public bool AllOn
	{
		 get { } //Length: 36
	}

	public static GillaCaveSwitch Instance
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public GillaCaveSwitch() { }

	private void All(bool state) { }

	private void Awake() { }

	private static Vector3 Eyes() { }

	public bool get_AllOff() { }

	public bool get_AllOn() { }

	[CompilerGenerated]
	public static GillaCaveSwitch get_Instance() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public static void Prepare(Vector3 at) { }

	[CompilerGenerated]
	private static void set_Instance(GillaCaveSwitch value) { }

	private void Start() { }

	public bool Wanted(Vector3 at) { }

}

