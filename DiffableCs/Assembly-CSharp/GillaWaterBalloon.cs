//Type is in global namespace

public class GillaWaterBalloon : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaWaterBalloon, bool> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Spawned>b__34_0(GillaWaterBalloon b) { }

	}

	private sealed class <Prefabs>d__59 : T, Func<SpriteCharacter, uint>, T, Func<SpriteGlyph, uint>, T
	{
		private int <>1__state; //Field offset: 0x10
		private GameObject <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private GillaSpawnables <spawnables>5__2; //Field offset: 0x28
		private Entry[] <>7__wrap2; //Field offset: 0x30
		private int <>7__wrap3; //Field offset: 0x38
		private Entry[] <>7__wrap4; //Field offset: 0x40
		private MonsterDirector[] <>7__wrap5; //Field offset: 0x48
		private Spawn[] <>7__wrap6; //Field offset: 0x50
		private int <>7__wrap7; //Field offset: 0x58
		private GillaItemDirector[] <>7__wrap8; //Field offset: 0x60
		private Kind[] <>7__wrap9; //Field offset: 0x68
		private GillaSplashDirector[] <>7__wrap10; //Field offset: 0x70
		private NetworkBootstrap[] <>7__wrap11; //Field offset: 0x78

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Prefabs>d__59(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator() { }

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public static readonly List<GillaWaterBalloon> All; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	public float breakSpeed; //Field offset: 0x70
	public float hitsAt; //Field offset: 0x74
	public float lasts; //Field offset: 0x78
	public GillaEggMess bits; //Field offset: 0x80
	public GillaEggMess puddle; //Field offset: 0x88
	public GillaEggMess splat; //Field offset: 0x90
	public AudioClip[] popSounds; //Field offset: 0x98
	public AudioClip[] splashSounds; //Field offset: 0xA0
	public Material[] colours; //Field offset: 0xA8
	private NetworkBool _Burst; //Field offset: 0xB0
	private bool burst; //Field offset: 0xB4
	private Vector3 lastAt; //Field offset: 0xB8
	private float letGoAt; //Field offset: 0xC4
	private float untouchedSince; //Field offset: 0xC8
	private int wasHand; //Field offset: 0xCC
	private int colour; //Field offset: 0xD0
	private readonly Holder holder; //Field offset: 0xD8

	private NetworkBool Burst
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public bool Popped
	{
		 get { } //Length: 8
	}

	private static GillaWaterBalloon() { }

	public GillaWaterBalloon() { }

	private void Awake() { }

	private void BurstHere(Vector3 at, Vector3 normal, int player) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private NetworkBool get_Burst() { }

	public bool get_Live() { }

	public bool get_Popped() { }

	private void Hide() { }

	private void Lay(Vector3 at, Vector3 normal, bool onSomeone) { }

	private void LooksForSomeone(Vector3 a, Vector3 b) { }

	private static uint Mix(uint x) { }

	private static bool Near(Vector3 a, Vector3 b, Vector3 top, float down, float round, out Vector3 at) { }

	private void OnCollisionEnter(Collision hit) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Paint(int which) { }

	private void Pop(Vector3 at, Vector3 normal, int player, GillaDummy dummy) { }

	public void RPC_Burst(Vector3 at, Vector3 normal, int player, NetworkId dummy, RpcInfo info = null) { }

	protected static void RPC_Burst@Invoker2545901922(in RpcInvokeContext context) { }

	private void set_Burst(NetworkBool value) { }

	public void Smash() { }

	public override void Spawned() { }

	private void Start() { }

	private void Update() { }

}

