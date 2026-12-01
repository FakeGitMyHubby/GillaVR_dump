//Type is in global namespace

public class GillaCaveSwitch : MonoBehaviour
{
	private static GillaCaveSwitch <Instance>k__BackingField; //Field offset: 0x0
	public static bool Held; //Field offset: 0x8
	public GameObject[] parts; //Field offset: 0x20
	public Bounds below; //Field offset: 0x28
	public Bounds[] belowToo; //Field offset: 0x40
	public Bounds room; //Field offset: 0x48
	public Bounds front; //Field offset: 0x60
	public GillaDoor door; //Field offset: 0x78
	public int perFrame; //Field offset: 0x80
	public float offAfter; //Field offset: 0x84
	public NetworkObject oreField; //Field offset: 0x88
	private int on; //Field offset: 0x90
	private float wantedAt; //Field offset: 0x94
	private bool leaving; //Field offset: 0x98
	private bool[] solid; //Field offset: 0xA0
	private Renderer[][] drawn; //Field offset: 0xA8
	private bool[][] drawnOn; //Field offset: 0xB0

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
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public bool Solid
	{
		 get { } //Length: 8
	}

	public GillaCaveSwitch() { }

	private void All(bool state) { }

	private void Awake() { }

	private static Vector3 Eyes() { }

	public bool get_AllOff() { }

	public bool get_AllOn() { }

	public static GillaCaveSwitch get_Instance() { }

	public bool get_Solid() { }

	public bool Inside(Vector3 p) { }

	public bool IsSolid(int i) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public static void Prepare(Vector3 at) { }

	private static void set_Instance(GillaCaveSwitch value) { }

	public void Sort() { }

	private void Start() { }

	private void Switch(int i, bool state) { }

	public static bool TakesOver(Vector3 p, PlayerRef mover) { }

	public static bool Unsolid(Vector3 p) { }

	public bool Wanted(Vector3 at) { }

}

