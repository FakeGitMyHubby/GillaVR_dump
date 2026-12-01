//Type is in global namespace

public class GillaHands : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HandPoser, bool> <>9__30_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Start>b__30_0(HandPoser p) { }

	}

	private sealed class <Send>d__33 : T, Func<IAsyncResult, TInstance>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaGroupJoin <>4__this; //Field offset: 0x20
		public Lobby kind; //Field offset: 0x28
		public int n; //Field offset: 0x2C
		private <>c__DisplayClass33_0 <>8__1; //Field offset: 0x30
		public List<NetworkApe> group; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Send>d__33(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public static Func<GillaItem, Vector3, Vector3, bool> LettingGo; //Field offset: 0x0
	public static Func<int, Vector3, GillaItem> Reaching; //Field offset: 0x8
	public static Func<int, Vector3, GillaItem> Dispensing; //Field offset: 0x10
	private static GillaHands you; //Field offset: 0x18
	public float reach; //Field offset: 0x20
	public float throwBoost; //Field offset: 0x24
	public AudioClip[] pickUps; //Field offset: 0x28
	public AudioClip[] putDowns; //Field offset: 0x30
	private readonly GillaItem[] holding; //Field offset: 0x38
	private readonly Vector3[] heldAt; //Field offset: 0x40
	private readonly Vector3[] settling; //Field offset: 0x48
	private readonly Quaternion[] heldTurn; //Field offset: 0x50
	private readonly HeldShape[] shapes; //Field offset: 0x58
	private readonly bool[] knocking; //Field offset: 0x60
	private readonly bool[] was; //Field offset: 0x68
	private readonly bool[] testHeld; //Field offset: 0x70
	private readonly Vector3[,] trailAt; //Field offset: 0x78
	private readonly Quaternion[,] trailTurn; //Field offset: 0x80
	private readonly float[] trailTime; //Field offset: 0x88
	private int head; //Field offset: 0x90
	private int frames; //Field offset: 0x94
	private Player gt; //Field offset: 0x98
	private Collider[] rig; //Field offset: 0xA0
	private HandPoser[] posers; //Field offset: 0xA8

	public GillaHands() { }

	private static Vector3 Abs(Vector3 v) { }

	private static bool Allowed(GillaItem item) { }

	private void Awake() { }

	public static bool Bind(int hand, GillaItem item) { }

	private static void Box(Transform t, Vector3 middle, Vector3 e, Vector3 s, Action<Vector3, float> ball) { }

	private static int Count(float half, float r) { }

	public static void Drop(GillaItem item) { }

	private void Fingers(int h, float k) { }

	private static List<Vector3> Furthest(Vector3[] points, Vector3 middle, int many) { }

	private static bool Grip(XRNode node, bool holding) { }

	public static void GripForTest(int hand, bool closed) { }

	public static Vector3 HandPoint(int hand) { }

	public static GillaItem Holding(int hand) { }

	public static void IgnoreYou(Collider[] colliders) { }

	internal static void InHand(int h, GillaItem item) { }

	private void LateUpdate() { }

	private void LetGo(int h, bool thrown) { }

	private void MouseHands(bool free) { }

	private GillaItem Nearest(Vector3 at) { }

	private static Vector3 NearestOn(GillaItem item, Vector3 at) { }

	private void OnDestroy() { }

	private Vector3 Point(int h) { }

	public static bool Reaches(int hand) { }

	private void Record() { }

	private static HeldShape ShapeOf(GillaItem item, Quaternion toHand, Vector3 at, Vector3 from) { }

	private static float Spread(int i, int n) { }

	private void Start() { }

	private void Take(int h, GillaItem item) { }

	public static void TakeForTest(int hand, GillaItem item) { }

	private void Throw(int h, out Vector3 velocity, out Vector3 spin) { }

	public static void ThrowForTest(int hand, Vector3 velocity) { }

	private void Touches() { }

	private Quaternion Turn(int h) { }

	public static void Unbind(GillaItem item) { }

}

