//Type is in global namespace

public class GillaSandboxPress : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Under> <>9__37_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Meet>b__37_0(Under x, Under y) { }

	}

	private sealed class <>c__DisplayClass38_0
	{
		public GillaSandboxPress <>4__this; //Field offset: 0x10
		public KillCam kc; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <Gather>b__0(GoreSection section, Vector3 at) { }

		internal void <Gather>b__1() { }

	}

	private sealed class <>c__DisplayClass38_1
	{
		public GillaDummy dd; //Field offset: 0x10
		public <>c__DisplayClass38_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass38_1() { }

		internal void <Gather>b__2(GoreSection section, Vector3 at) { }

		internal void <Gather>b__3() { }

	}

	private sealed class <>c__DisplayClass38_2
	{
		public GillaSandboxProp pp; //Field offset: 0x10

		public <>c__DisplayClass38_2() { }

		internal void <Gather>b__4() { }

	}

	private sealed class <>c__DisplayClass40_0
	{
		public Action<GoreSection, Vector3> hit; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

	}

	public enum Does : int
	{
		Be = null,
		Dummy = null,
		Clear = null,
		Prop = null,
		ClearProps = null,
		Press = null,
	}

	private enum Phase : int
	{
		Up = null,
		Windup = null,
		Down = null,
		Hold = null,
		Rising = null,
	}

	private struct Under
	{
		public float top; //Field offset: 0x0
		public Object thing; //Field offset: 0x8
		public int part; //Field offset: 0x10
		public Action hit; //Field offset: 0x18

	}

	private static readonly List<ValueTuple<GoreSection, Vector3, Vector3, float>> shapes; //Field offset: 0x0
	public Transform ram; //Field offset: 0x20
	public Transform rod; //Field offset: 0x28
	public Transform button; //Field offset: 0x30
	public Vector2 footprint; //Field offset: 0x38
	public float topY; //Field offset: 0x40
	public float bottomY; //Field offset: 0x44
	public float ramThick; //Field offset: 0x48
	public float rodTop; //Field offset: 0x4C
	public float windup; //Field offset: 0x50
	public float down; //Field offset: 0x54
	public float hold; //Field offset: 0x58
	public float rise; //Field offset: 0x5C
	public float stall; //Field offset: 0x60
	public AudioClip[] hissSounds; //Field offset: 0x68
	public AudioClip[] slamSounds; //Field offset: 0x70
	public AudioClip[] riseSounds; //Field offset: 0x78
	private Phase phase; //Field offset: 0x80
	private float t; //Field offset: 0x84
	private float ramY; //Field offset: 0x88
	private float downT; //Field offset: 0x8C
	private float stallLeft; //Field offset: 0x90
	private float shake; //Field offset: 0x94
	private int stalls; //Field offset: 0x98
	private readonly HashSet<ValueTuple<Object, int>> met; //Field offset: 0xA0
	private readonly List<Under> under; //Field offset: 0xA8

	public bool Busy
	{
		 get { } //Length: 16
	}

	private static GillaSandboxPress() { }

	public GillaSandboxPress() { }

	private void Add(float top, Object thing, int part, Action hit) { }

	private void Awake() { }

	private Vector3 Away(Vector3 world) { }

	private void DummyMet(GillaDummy d, GoreSection section, Vector3 at) { }

	private void Gather() { }

	public bool get_Busy() { }

	public void Go() { }

	private bool Inside(Vector3 world, float reach) { }

	private Vector3 Local(Vector3 world) { }

	private bool Meet(float from, float to) { }

	private void Parts(GillaWounds w, Object thing, Action<GoreSection, Vector3> hit) { }

	private void Place() { }

	private void Rumble(float strength) { }

	private void Update() { }

	private void YouMet(KillCam kc, GoreSection section, Vector3 at) { }

	private static Dismemberment YourBody() { }

}

