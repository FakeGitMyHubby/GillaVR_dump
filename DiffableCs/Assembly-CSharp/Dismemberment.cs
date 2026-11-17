//Type is in global namespace

[DefaultExecutionOrder(-200)]
public class Dismemberment : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal bool <SetCaps>b__0(Part p) { }

	}

	[CompilerGenerated]
	private sealed class <Worn>d__58 : T, T, T, T, T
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
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Worn>d__58(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator() { }

		[DebuggerHidden]
		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public class Part
	{
		public ApePart id; //Field offset: 0x10
		[Tooltip("The part's own mesh. Empty when this copy has no such part (the first-person body has no head).")]
		public SkinnedMeshRenderer renderer; //Field offset: 0x18
		[Tooltip("Where it tears: the neck or shoulder end of the part.")]
		public Transform joint; //Field offset: 0x20
		[Tooltip("Points from the body out along the part (shoulder -> elbow, neck -> head).")]
		public Transform jointOut; //Field offset: 0x28
		[Tooltip("Bloody cap on the body, hidden until the part is torn.")]
		public GameObject stump; //Field offset: 0x30
		[HideInInspector]
		public bool torn; //Field offset: 0x38
		[HideInInspector]
		public bool sawn; //Field offset: 0x39
		[HideInInspector]
		public Vector4 sawPlane; //Field offset: 0x3C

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
	[Tooltip("Only one copy of a player should throw the torn piece (the full-body one); the others just hide the part.")]
	public bool spawnPieces; //Field offset: 0x28
	public Material bloodMaterial; //Field offset: 0x30
	public Material fleshMaterial; //Field offset: 0x38
	[Tooltip("Torn pieces disappear after this many seconds.")]
	public float pieceLifetime; //Field offset: 0x40
	[Header("Sound")]
	[Tooltip("One is picked at random when a part comes off (played by the copy that sprays, so it never doubles).")]
	public AudioClip[] tearSounds; //Field offset: 0x48
	[Range(0, 1)]
	public float tearVolume; //Field offset: 0x50
	[Tooltip("A torn piece landing on the floor.")]
	public AudioClip[] dropSounds; //Field offset: 0x58
	[Header("Blood")]
	[Tooltip("How long the stump keeps spurting, seconds.")]
	public float bleedSeconds; //Field offset: 0x60
	[Tooltip("Heartbeat spurts over that time, each weaker than the last.")]
	public int bleedPulses; //Field offset: 0x64
	[Tooltip("Droplets in the first gush.")]
	public int gushDroplets; //Field offset: 0x68
	[HideInInspector]
	public int pieceOwner; //Field offset: 0x6C
	private readonly int[] sawnAgain; //Field offset: 0x70
	private readonly List<GameObject> pieces; //Field offset: 0x78
	private List<SkinnedMeshRenderer> capped; //Field offset: 0x80
	private Material capFlesh; //Field offset: 0x88
	[CompilerGenerated]
	private Action<ApePart, GameObject> PartTorn; //Field offset: 0x90
	[CompilerGenerated]
	private Action PartsReset; //Field offset: 0x98

	public event Action PartsReset
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action<ApePart, GameObject> PartTorn
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private static Dismemberment() { }

	public Dismemberment() { }

	[CompilerGenerated]
	internal static void <SpawnPiece>g__Clear|43_0(Collider c, ref <>c__DisplayClass43_0 unnamed_param_1) { }

	[CompilerGenerated]
	public void add_PartsReset(Action value) { }

	[CompilerGenerated]
	public void add_PartTorn(Action<ApePart, GameObject> value) { }

	private void Awake() { }

	public Part Find(ApePart id) { }

	public bool IsTorn(ApePart id) { }

	private static Transform NearestBone(Part p, Vector3 at) { }

	[CompilerGenerated]
	public void remove_PartsReset(Action value) { }

	[CompilerGenerated]
	public void remove_PartTorn(Action<ApePart, GameObject> value) { }

	public void ResetAll() { }

	public void Sawn(ApePart id, GameObject piece, Vector3 at, Vector3 outWay, Along along) { }

	public void SetCaps() { }

	private GameObject SpawnPiece(Part p, Vector3 impulse) { }

	private Vector3 SprayDir(Part p) { }

	public void Take(GameObject piece) { }

	public List<GameObject> TakePieces() { }

	public void Tear(ApePart id, Vector3 impulse) { }

	public static Material[] WithCaps(SkinnedMeshRenderer skin) { }

}

