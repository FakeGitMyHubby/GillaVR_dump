//Type is in global namespace

public class CrushHammer : MonoBehaviour
{
	private static GillaGoreAssets gore; //Field offset: 0x0
	private Transform head; //Field offset: 0x20
	private bool mine; //Field offset: 0x28
	private Vector3 last; //Field offset: 0x2C
	private Vector3 swung; //Field offset: 0x38
	private bool haveLast; //Field offset: 0x44
	private float swungFor; //Field offset: 0x48
	private readonly Dictionary<Object, float> crushedAt; //Field offset: 0x50
	private int <Crushes>k__BackingField; //Field offset: 0x58
	private string <LastCrushed>k__BackingField; //Field offset: 0x60

	public int Crushes
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector3 HeadAt
	{
		 get { } //Length: 136
	}

	public string LastCrushed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector3 Swing
	{
		 get { } //Length: 12
	}

	public bool Watching
	{
		 get { } //Length: 120
	}

	public CrushHammer() { }

	public static string BoneOf(GoreSection s) { }

	public static void Crunch(Vector3 at) { }

	public int get_Crushes() { }

	public Vector3 get_HeadAt() { }

	public string get_LastCrushed() { }

	public Vector3 get_Swing() { }

	public bool get_Watching() { }

	private void LateUpdate() { }

	private void Mark(Object who, string name) { }

	private void OnEnable() { }

	private bool Recently(Object who) { }

	private static void ResetStatics() { }

	private void set_Crushes(int value) { }

	private void set_LastCrushed(string value) { }

	private void Start() { }

	public bool Strike(Vector3 at, float reach, Vector3 swing) { }

	internal static Vector3 WayOn(GillaWounds w, GoreSection section, Vector3 point, Vector3 swing) { }

}

