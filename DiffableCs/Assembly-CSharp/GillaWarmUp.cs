//Type is in global namespace

public class GillaWarmUp : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"r", "mesh"})]
		public static Func<Renderer, ValueTuple<Renderer, Mesh>> <>9__42_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"r", "mesh"})]
		public static Func<ValueTuple<Renderer, Mesh>, int> <>9__42_1; //Field offset: 0x10
		public static Func<Material, bool> <>9__42_2; //Field offset: 0x18
		public static Func<NetworkBootstrap, NetworkObject> <>9__45_0; //Field offset: 0x20
		public static Func<NetworkObject, bool> <>9__45_1; //Field offset: 0x28
		public static Func<SkinnedMeshRenderer, bool> <>9__45_2; //Field offset: 0x30
		public static Func<SkinnedMeshRenderer, Material[]> <>9__45_3; //Field offset: 0x38
		public static Func<Material[], bool> <>9__45_4; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal ValueTuple<Renderer, Mesh> <Make>b__42_0(Renderer r) { }

		internal int <Make>b__42_1(ValueTuple<Renderer, Mesh> x) { }

		internal bool <Make>b__42_2(Material m) { }

		internal NetworkObject <Practice>b__45_0(NetworkBootstrap n) { }

		internal bool <Practice>b__45_1(NetworkObject p) { }

		internal bool <Practice>b__45_2(SkinnedMeshRenderer s) { }

		internal Material[] <Practice>b__45_3(SkinnedMeshRenderer s) { }

		internal bool <Practice>b__45_4(Material[] m) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass55_0
	{
		public List<AudioClip> clips; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <Others>d__60 : T, T, T, TDictionary, T
	{
		private int <>1__state; //Field offset: 0x10
		private Material <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private GillaGoreAssets <gore>5__2; //Field offset: 0x28
		private Material[] <>7__wrap2; //Field offset: 0x30
		private int <>7__wrap3; //Field offset: 0x38
		private Piece[] <>7__wrap4; //Field offset: 0x40

		private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current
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
		public <Others>d__60(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator() { }

		[DebuggerHidden]
		private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class Drop`1 : T, T
	{

		public Drop`1() { }

		public void Dispose() { }

		public T[] Process(T[] buf) { }

	}

	private const float Size = null; //Field offset: 0x0
	private const float Ahead = null; //Field offset: 0x0
	public const int FramesEach = null; //Field offset: 0x0
	public static readonly HashSet<string> Warmed; //Field offset: 0x0
	private const int PracticeBody = null; //Field offset: 0x0
	[CompilerGenerated]
	private static int <LensFrames>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static int <LensPostFrames>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private static GraphicsFormat <LensColour>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static GraphicsFormat <LensDepth>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private static bool <KilledPractice>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Specks>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <PracticeMs>k__BackingField; //Field offset: 0x28
	private Mesh little; //Field offset: 0x30
	private Mesh ripSkin; //Field offset: 0x38
	private Material ripMat; //Field offset: 0x40
	private Material fleshMat; //Field offset: 0x48
	private Material boneMat; //Field offset: 0x50
	private Material[] unhurtMats; //Field offset: 0x58
	private readonly List<Mesh> baked; //Field offset: 0x60
	private Light lamp; //Field offset: 0x68
	private Volume dread; //Field offset: 0x70
	private int frame; //Field offset: 0x78
	private Camera[] lensCopies; //Field offset: 0x80
	private RenderTexture lensTarget; //Field offset: 0x88

	public static bool KilledPractice
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static GraphicsFormat LensColour
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static GraphicsFormat LensDepth
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static int LensFrames
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static int LensPostFrames
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public long PracticeMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int Specks
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaWarmUp() { }

	public GillaWarmUp() { }

	[CompilerGenerated]
	internal static void <Sounds>g__Add|55_0(AudioClip[] these, ref <>c__DisplayClass55_0 unnamed_param_1) { }

	private void Drawn(ScriptableRenderContext context, Camera cam) { }

	private Mesh Four(Mesh from) { }

	[CompilerGenerated]
	public static bool get_KilledPractice() { }

	[CompilerGenerated]
	public static GraphicsFormat get_LensColour() { }

	[CompilerGenerated]
	public static GraphicsFormat get_LensDepth() { }

	[CompilerGenerated]
	public static int get_LensFrames() { }

	[CompilerGenerated]
	public static int get_LensPostFrames() { }

	[CompilerGenerated]
	public long get_PracticeMs() { }

	[CompilerGenerated]
	public int get_Specks() { }

	private void KillPractice(Transform under, Dismemberment from) { }

	private void LateUpdate() { }

	private void LensCopies() { }

	private Mesh Little() { }

	private void Make() { }

	private static Mesh MeshOf(Renderer r) { }

	private void OnDestroy() { }

	[IteratorStateMachine(typeof(<Others>d__60))]
	private static IEnumerable<Material> Others() { }

	private void Piece(SkinnedMeshRenderer skin, Material[] mats) { }

	private void Plain(string name, Mesh mesh, Material mat) { }

	private void Practice() { }

	private void PracticeParticles() { }

	[IteratorStateMachine(typeof(<Prefabs>d__59))]
	private static IEnumerable<GameObject> Prefabs() { }

	public static GillaWarmUp Run() { }

	private void SawPractice(Transform under) { }

	[CompilerGenerated]
	private static void set_KilledPractice(bool value) { }

	[CompilerGenerated]
	private static void set_LensColour(GraphicsFormat value) { }

	[CompilerGenerated]
	private static void set_LensDepth(GraphicsFormat value) { }

	[CompilerGenerated]
	private static void set_LensFrames(int value) { }

	[CompilerGenerated]
	private static void set_LensPostFrames(int value) { }

	[CompilerGenerated]
	private void set_PracticeMs(long value) { }

	[CompilerGenerated]
	private void set_Specks(int value) { }

	public static string Signature(Renderer r, Material m) { }

	private static void Sounds() { }

	private void Speck(Mesh mesh, Material[] mats, Renderer like, bool lightmapped) { }

}

