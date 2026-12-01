//Type is in global namespace

public class GillaItemDirector : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Kind, bool> <>9__34_0; //Field offset: 0x8
		public static Func<Kind, GillaItem> <>9__34_1; //Field offset: 0x10
		public static Func<GillaItem, string> <>9__34_2; //Field offset: 0x18
		public static Func<IGrouping<string, GillaItem>, ValueTuple<string, int>> <>9__34_3; //Field offset: 0x20
		public static Func<ValueTuple<string, int>, int> <>9__34_4; //Field offset: 0x28
		public static Func<ValueTuple<string, int>, string> <>9__34_5; //Field offset: 0x30
		public static Predicate<GameObject> <>9__37_0; //Field offset: 0x38
		public static Func<Kind, bool> <>9__46_0; //Field offset: 0x40
		public static Func<Kind, float> <>9__46_1; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool <Pick>b__46_0(Kind k) { }

		internal float <Pick>b__46_1(Kind k) { }

		internal bool <Prices>b__34_0(Kind k) { }

		internal GillaItem <Prices>b__34_1(Kind k) { }

		internal string <Prices>b__34_2(GillaItem i) { }

		internal ValueTuple<string, int> <Prices>b__34_3(IGrouping<string, GillaItem> g) { }

		internal int <Prices>b__34_4(ValueTuple<string, int> p) { }

		internal string <Prices>b__34_5(ValueTuple<string, int> p) { }

		internal bool <Update>b__37_0(GameObject go) { }

	}

	private sealed class <FitOrder>d__114 : Func<short, short>, T, Func<int, List<Vertex>>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <FitOrder>d__114(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Kind
	{
		public GameObject prefab; //Field offset: 0x10
		public float chance; //Field offset: 0x18
		public Vector3 lie; //Field offset: 0x1C
		public float lift; //Field offset: 0x28

		public Kind() { }

	}

	public class Spot
	{
		public Kind kind; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18

		public Spot() { }

	}

	private static GillaItemDirector <Instance>k__BackingField; //Field offset: 0x0
	public Kind[] kinds; //Field offset: 0x20
	public Vector3[] places; //Field offset: 0x28
	public int most; //Field offset: 0x30
	public int first; //Field offset: 0x34
	public Vector2 every; //Field offset: 0x38
	public float lasts; //Field offset: 0x40
	public Kind keycard; //Field offset: 0x48
	public Vector3 keycardAt; //Field offset: 0x50
	public Spot[] spots; //Field offset: 0x60
	public float spotRefill; //Field offset: 0x68
	private readonly List<GameObject> local; //Field offset: 0x70
	private float offlineFor; //Field offset: 0x78
	private float nextAt; //Field offset: 0x7C
	private float nextKeycard; //Field offset: 0x80
	private float nextCard; //Field offset: 0x84
	private float joinedAt; //Field offset: 0x88
	private float[] spotGone; //Field offset: 0x90
	private NetworkRunner joined; //Field offset: 0x98
	private GillaItem card; //Field offset: 0xA0

	public static GillaItemDirector Instance
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public GillaItem YourCard
	{
		 get { } //Length: 8
	}

	public GillaItemDirector() { }

	private bool <Spots>b__40_0(GillaItem i) { }

	public static bool AnyoneNear(Vector3 p, float within = null) { }

	private void Awake() { }

	private void ClearLocal() { }

	private bool Due(bool online) { }

	public static GillaItemDirector get_Instance() { }

	public GillaItem get_YourCard() { }

	private int Lying(bool online) { }

	private GillaItem Make(NetworkRunner runner, Kind kind, Nullable<Vector3> place) { }

	private void MakeCard() { }

	public GillaItem MakeNow(int k, Vector3 at) { }

	private static float Nearest(Vector3 p) { }

	private void OnDestroy() { }

	public bool OnSpot(Vector3 p) { }

	private Kind Pick() { }

	private bool PlaceFor(out Vector3 at) { }

	public ValueTuple<string, int>[] Prices() { }

	private static void set_Instance(GillaItemDirector value) { }

	private void Spots(NetworkRunner runner) { }

	public bool Stays(GillaItem item) { }

	private void ThrowAwayCard() { }

	private void Update() { }

}

