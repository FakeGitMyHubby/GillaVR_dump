//Type is in global namespace

public class GillaMineZones : MonoBehaviour
{
	private struct <>c__DisplayClass18_0
	{
		public Color32[] px; //Field offset: 0x0

	}

	private static GillaMineZones <Instance>k__BackingField; //Field offset: 0x0
	public static bool Hidden; //Field offset: 0x8
	public Zone[] zones; //Field offset: 0x20
	public int near; //Field offset: 0x28
	private int <Here>k__BackingField; //Field offset: 0x2C
	private int shown; //Field offset: 0x30
	private float next; //Field offset: 0x34

	public int Here
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string HereName
	{
		 get { } //Length: 120
	}

	public static GillaMineZones Instance
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public GillaMineZones() { }

	public bool Drawn(int i, int here) { }

	private static void Forget() { }

	public int get_Here() { }

	public string get_HereName() { }

	public static GillaMineZones get_Instance() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public static void Prepare(Vector3 at) { }

	private void set_Here(int value) { }

	private static void set_Instance(GillaMineZones value) { }

	private void Show(int here) { }

	public int ZoneAt(Vector3 world) { }

}

