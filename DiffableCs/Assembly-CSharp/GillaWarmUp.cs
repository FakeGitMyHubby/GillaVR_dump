//Type is in global namespace

public class GillaWarmUp : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, ValueTuple<Renderer, Mesh>> <>9__42_0; //Field offset: 0x8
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

	private struct <>c__DisplayClass55_0
	{
		public List<AudioClip> clips; //Field offset: 0x0

	}

	private sealed class <Others>d__60 : Func<float, float>, T, Func<SkinnedMeshRenderer, Material[]>, T, Func<SkinnedMeshRenderer, bool>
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Others>d__60(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator() { }

		private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <Send>d__19 : T, Func<float, float>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public byte[] wav; //Field offset: 0x20
		public Meta meta; //Field offset: 0x28
		public Action<bool, string> done; //Field offset: 0x30
		private UnityWebRequest <req>5__2; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Send>d__19(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public static readonly HashSet<string> Warmed; //Field offset: 0x0
	private static int <LensFrames>k__BackingField; //Field offset: 0x8
	private static int <LensPostFrames>k__BackingField; //Field offset: 0xC
	private static GraphicsFormat <LensColour>k__BackingField; //Field offset: 0x10
	private static GraphicsFormat <LensDepth>k__BackingField; //Field offset: 0x14
	private static bool <KilledPractice>k__BackingField; //Field offset: 0x18
	private int <Specks>k__BackingField; //Field offset: 0x20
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
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static GraphicsFormat LensColour
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static GraphicsFormat LensDepth
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int LensFrames
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int LensPostFrames
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public long PracticeMs
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int Specks
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaWarmUp() { }

	public GillaWarmUp() { }

	internal static void <Sounds>g__Add|55_0(AudioClip[] these, ref <>c__DisplayClass55_0 unnamed_param_1) { }

	private void Drawn(ScriptableRenderContext context, Camera cam) { }

	private Mesh Four(Mesh from) { }

	public static bool get_KilledPractice() { }

	public static GraphicsFormat get_LensColour() { }

	public static GraphicsFormat get_LensDepth() { }

	public static int get_LensFrames() { }

	public static int get_LensPostFrames() { }

	public long get_PracticeMs() { }

	public int get_Specks() { }

	private void KillPractice(Transform under, Dismemberment from) { }

	private void LateUpdate() { }

	private void LensCopies() { }

	private Mesh Little() { }

	private void Make() { }

	private static Mesh MeshOf(Renderer r) { }

	private void OnDestroy() { }

	private static IEnumerable<Material> Others() { }

	private void Piece(SkinnedMeshRenderer skin, Material[] mats) { }

	private void Plain(string name, Mesh mesh, Material mat) { }

	private void Practice() { }

	private void PracticeParticles() { }

	private static IEnumerable<GameObject> Prefabs() { }

	public static GillaWarmUp Run() { }

	private void SawPractice(Transform under) { }

	private static void set_KilledPractice(bool value) { }

	private static void set_LensColour(GraphicsFormat value) { }

	private static void set_LensDepth(GraphicsFormat value) { }

	private static void set_LensFrames(int value) { }

	private static void set_LensPostFrames(int value) { }

	private void set_PracticeMs(long value) { }

	private void set_Specks(int value) { }

	public static string Signature(Renderer r, Material m) { }

	private static void Sounds() { }

	private void Speck(Mesh mesh, Material[] mats, Renderer like, bool lightmapped) { }

}

