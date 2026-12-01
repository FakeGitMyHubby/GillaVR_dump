//Type is in global namespace

public class GillaFreecam : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Pick>b__37_0(RaycastHit a, RaycastHit b) { }

	}

	private struct <>c__DisplayClass26_0
	{
		public float[] aspect; //Field offset: 0x0
		public float areaW; //Field offset: 0x8

	}

	private sealed class <>c__DisplayClass36_0
	{
		public GillaGlass glass; //Field offset: 0x10
		public Rigidbody body; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

	}

	private sealed class <>c__DisplayClass36_1
	{
		public Vector3 at; //Field offset: 0x10
		public Vector3 push; //Field offset: 0x1C
		public <>c__DisplayClass36_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass36_1() { }

		internal void <Resolve>b__0() { }

	}

	private struct Pressable
	{
		public Component thing; //Field offset: 0x0
		public float radius; //Field offset: 0x8
		public Action press; //Field offset: 0x10
		public string label; //Field offset: 0x18

	}

	private static bool <On>k__BackingField; //Field offset: 0x0
	public static bool GIsTaken; //Field offset: 0x1
	private Camera cam; //Field offset: 0x20
	private Camera player; //Field offset: 0x28
	private AudioListener ear; //Field offset: 0x30
	private AudioListener playerEar; //Field offset: 0x38
	private float yaw; //Field offset: 0x40
	private float pitch; //Field offset: 0x44
	private float speed; //Field offset: 0x48
	private float hintUntil; //Field offset: 0x4C
	private float nextLook; //Field offset: 0x50
	private float nextNet; //Field offset: 0x54
	private float pressablesAt; //Field offset: 0x58
	private string under; //Field offset: 0x60
	private string net; //Field offset: 0x68
	private readonly List<Pressable> pressables; //Field offset: 0x70
	private GUIStyle style; //Field offset: 0x78

	public static bool On
	{
		 get { } //Length: 72
		private set { } //Length: 80
	}

	public Camera View
	{
		 get { } //Length: 8
	}

	public GillaFreecam() { }

	public void BringPlayer() { }

	public string ClickAt(Vector2 at) { }

	private void Enter() { }

	public static bool get_On() { }

	public Camera get_View() { }

	private void Leave() { }

	public void LookFrom(Vector3 from, Vector3 at) { }

	private static string Network() { }

	private void OnDestroy() { }

	private void OnGUI() { }

	private static bool Pick(Ray ray, out RaycastHit hit) { }

	private List<Pressable> Pressables() { }

	private Action Resolve(Ray ray, out string label) { }

	private static void set_On(bool value) { }

	private void Start() { }

	public void Switch() { }

	private void Update() { }

}

