//Type is in global namespace

public class GillaSandboxButton : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__32_0; //Field offset: 0x8
		public static Predicate<GameObject> <>9__35_0; //Field offset: 0x10
		public static Predicate<GillaSandboxProp> <>9__47_0; //Field offset: 0x18
		public static OnBeforeSpawned <>9__47_1; //Field offset: 0x20
		public static Predicate<GillaDummy> <>9__53_0; //Field offset: 0x28
		public static Predicate<GillaDummy> <>9__56_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <Awake>b__32_0() { }

		internal bool <get_MineNow>b__56_0(GillaDummy d) { }

		internal bool <SpawnDummy>b__53_0(GillaDummy d) { }

		internal bool <SpawnProp>b__47_0(GillaSandboxProp p) { }

		internal void <SpawnProp>b__47_1(NetworkRunner r, NetworkObject o) { }

		internal bool <Update>b__35_0(GameObject g) { }

	}

	private static readonly int BaseColorId; //Field offset: 0x0
	public Does does; //Field offset: 0x20
	public int monster; //Field offset: 0x24
	public string kind; //Field offset: 0x28
	public Transform pad; //Field offset: 0x30
	public float padRadius; //Field offset: 0x38
	public Transform cap; //Field offset: 0x40
	public Renderer lamp; //Field offset: 0x48
	public float reach; //Field offset: 0x50
	public float travel; //Field offset: 0x54
	public Color readyColour; //Field offset: 0x58
	public Color busyColour; //Field offset: 0x68
	public AudioClip[] clickSounds; //Field offset: 0x78
	private BoxCollider box; //Field offset: 0x80
	private MaterialPropertyBlock block; //Field offset: 0x88
	private Vector3 capRest; //Field offset: 0x90
	private bool touching; //Field offset: 0x9C
	private int shown; //Field offset: 0xA0
	private float nextPush; //Field offset: 0xA4
	private float depth; //Field offset: 0xA8

	private bool Busy
	{
		 get { } //Length: 36
	}

	private static GillaSandboxButton() { }

	public GillaSandboxButton() { }

	private void Awake() { }

	public void Click() { }

	private bool get_Busy() { }

	private void Push(int hand) { }

	private void Show(bool busy) { }

	private int TouchingHand(Player gt) { }

	private void Update() { }

}

