//Type is in global namespace

public class GillaPlaces : MonoBehaviour
{
	private sealed class <>c__DisplayClass52_0
	{
		public float now; //Field offset: 0x10
		public int who; //Field offset: 0x14

		public <>c__DisplayClass52_0() { }

		internal bool <ThirdQuickHit>b__0(ValueTuple<int, float> h) { }

		internal bool <ThirdQuickHit>b__1(ValueTuple<int, float> h) { }

	}

	private static GillaPlaces instance; //Field offset: 0x0
	private static Nullable<Bounds> school; //Field offset: 0x8
	private static Transform schoolMeasured; //Field offset: 0x28
	private static float schoolLookedAt; //Field offset: 0x30
	public Place[] places; //Field offset: 0x20
	private int current; //Field offset: 0x28

	public static int Current
	{
		 get { } //Length: 196
	}

	public static string CurrentName
	{
		 get { } //Length: 332
	}

	private static GillaPlaces() { }

	public GillaPlaces() { }

	private void Apply(int p) { }

	public static bool AreaNamed(string name, out Bounds area) { }

	private void Awake() { }

	private static Vector3 Eyes() { }

	private int Find(Vector3 at) { }

	private static void ForgetSchool() { }

	public static int get_Current() { }

	public static string get_CurrentName() { }

	public bool InMode(Vector3 at, out Lobby mode) { }

	public static bool InSchool(Vector3 at) { }

	private void KeepOut() { }

	private void LateUpdate() { }

	private static void MeasureSchool() { }

	private void OnDestroy() { }

	public static void Prepare(Vector3 at) { }

	private void Start() { }

}

