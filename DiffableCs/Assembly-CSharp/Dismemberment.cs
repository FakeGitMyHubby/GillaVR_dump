//Type is in global namespace

public class Dismemberment : MonoBehaviour
{
	private sealed class <>c__DisplayClass32_0
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal bool <SetCaps>b__0(Part p) { }

	}

	private sealed class <Worn>d__74 : Func<char, bool>, T, Func<Character, uint>, T, Func<Codec, bool>
	{
		private int <>1__state; //Field offset: 0x10
		private GameObject <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CosmeticWearer <>4__this; //Field offset: 0x28
		private List<GameObject>[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private Enumerator<GameObject> <>7__wrap3; //Field offset: 0x40

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Worn>d__74(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator() { }

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Part
	{
		public ApePart id; //Field offset: 0x10
		public SkinnedMeshRenderer renderer; //Field offset: 0x18
		public Transform joint; //Field offset: 0x20
		public Transform jointOut; //Field offset: 0x28
		public GameObject stump; //Field offset: 0x30
		public bool torn; //Field offset: 0x38
		public bool sawn; //Field offset: 0x39
		public Vector4 sawPlane; //Field offset: 0x3C
		public Transform sawnOn; //Field offset: 0x50
		public Vector3 sawnAt; //Field offset: 0x58
		public bool burst; //Field offset: 0x64

		public Part() { }

	}

	private static readonly ProfilerMarker TearMark; //Field offset: 0x0
	private static readonly ProfilerMarker TearPieceMark; //Field offset: 0x8
	private static readonly ProfilerMarker TearCapsMark; //Field offset: 0x10
	private static readonly ProfilerMarker TearSoundMark; //Field offset: 0x18
	private static readonly ProfilerMarker TearBloodMark; //Field offset: 0x20
	private static readonly ProfilerMarker TearStainsMark; //Field offset: 0x28
	private static readonly ProfilerMarker TearStrandsMark; //Field offset: 0x30
	private static Material anyFlesh; //Field offset: 0x38
	public Part[] parts; //Field offset: 0x20
	public bool spawnPieces; //Field offset: 0x28
	public Material bloodMaterial; //Field offset: 0x30
	public Material fleshMaterial; //Field offset: 0x38
	public float pieceLifetime; //Field offset: 0x40
	public AudioClip[] tearSounds; //Field offset: 0x48
	public float tearVolume; //Field offset: 0x50
	public AudioClip[] dropSounds; //Field offset: 0x58
	public float bleedSeconds; //Field offset: 0x60
	public int bleedPulses; //Field offset: 0x64
	public int gushDroplets; //Field offset: 0x68
	public int pieceOwner; //Field offset: 0x6C
	private readonly int[] sawnAgain; //Field offset: 0x70
	private readonly List<GameObject> pieces; //Field offset: 0x78
	private List<SkinnedMeshRenderer> capped; //Field offset: 0x80
	private Material capFlesh; //Field offset: 0x88
	private Action<ApePart, GameObject> PartTorn; //Field offset: 0x90
	private Action PartsReset; //Field offset: 0x98

	public event Action PartsReset
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event Action<ApePart, GameObject> PartTorn
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public static Material Flesh
	{
		 get { } //Length: 88
	}

	public int Off
	{
		 get { } //Length: 80
	}

	private static Dismemberment() { }

	public Dismemberment() { }

	internal static void <SpawnPiece>g__Clear|53_0(Collider c, ref <>c__DisplayClass53_0 unnamed_param_1) { }

	public void add_PartsReset(Action value) { }

	public void add_PartTorn(Action<ApePart, GameObject> value) { }

	private void Awake() { }

	private void Burst(Part p, Vector3 from, Vector3 push, int seed) { }

	public Part Find(ApePart id) { }

	public static Material get_Flesh() { }

	public int get_Off() { }

	public bool IsTorn(ApePart id) { }

	private static Transform NearestBone(Part p, Vector3 at) { }

	public void remove_PartsReset(Action value) { }

	public void remove_PartTorn(Action<ApePart, GameObject> value) { }

	public void ResetAll() { }

	public void Sawn(ApePart id, GameObject piece, Vector3 at, Vector3 outWay, Along along) { }

	public void SetCaps() { }

	public void Shatter(ApePart id, Vector3 from, Vector3 push, int seed) { }

	private GameObject SpawnPiece(Part p, Vector3 impulse, float spin) { }

	private Vector3 SprayDir(Part p) { }

	public bool StumpNow(int pick, out Vector3 at) { }

	public void Take(GameObject piece) { }

	public List<GameObject> TakePieces() { }

	public void Tear(ApePart id, Vector3 impulse, float spin) { }

	public void Tear(ApePart id, Vector3 impulse) { }

	private void Tear(ApePart id, Vector3 impulse, float spin, bool burst, Vector3 from, int seed) { }

	public static Material[] WithCaps(SkinnedMeshRenderer skin) { }

}

