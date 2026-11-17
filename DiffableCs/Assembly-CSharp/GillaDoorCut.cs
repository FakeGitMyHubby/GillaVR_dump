//Type is in global namespace

public class GillaDoorCut : MonoBehaviour
{
	private const float MostLean = null; //Field offset: 0x0
	private const float Catch = null; //Field offset: 0x0
	[CompilerGenerated]
	private static int <Cutting>k__BackingField; //Field offset: 0x0
	private const float NoDoorSpeed = null; //Field offset: 0x0
	private const float MostPush = null; //Field offset: 0x0
	private const int SawnDrops = null; //Field offset: 0x0
	private const float BleedEvery = null; //Field offset: 0x0
	private const float Clear = null; //Field offset: 0x0
	private const float GiveUp = null; //Field offset: 0x0
	private const float GiveUpForGood = null; //Field offset: 0x0
	public static float LastReadyAfter; //Field offset: 0x4
	public static float LastFirstHalfMs; //Field offset: 0x8
	public static float LastSecondHalfMs; //Field offset: 0xC
	public static string LastMeshes; //Field offset: 0x10
	private static int halfFrame; //Field offset: 0x18
	private static int halvesOpen; //Field offset: 0x1C
	private GillaCorpse body; //Field offset: 0x20
	private GillaCorpse plus; //Field offset: 0x28
	private GillaCorpse minus; //Field offset: 0x30
	private GillaDoor door; //Field offset: 0x38
	private bool sawn; //Field offset: 0x40
	private Along along; //Field offset: 0x44
	private int seed; //Field offset: 0x6C
	private int stage; //Field offset: 0x70
	private List<Mesh> meshes; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"rb", "going", "spin"})]
	private List<ValueTuple<Rigidbody, Vector3, Vector3>> kept; //Field offset: 0x80
	private float since; //Field offset: 0x88
	private float nextBleed; //Field offset: 0x8C
	private float top; //Field offset: 0x90
	private float hips; //Field offset: 0x94
	private float bottom; //Field offset: 0x98
	private bool bleedPlus; //Field offset: 0x9C
	private Vector3 way; //Field offset: 0xA0
	private Vector3 pivot; //Field offset: 0xAC
	private Vector3 axis; //Field offset: 0xB8
	private readonly Vector3[] baseAt; //Field offset: 0xC8
	private readonly Quaternion[] baseTurn; //Field offset: 0xD0
	private readonly float[] push; //Field offset: 0xD8
	private float beganAt; //Field offset: 0xE0
	private CancellationTokenSource dropping; //Field offset: 0xE8
	private float madeAt; //Field offset: 0xF0

	public static int Cutting
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static bool MayGoMiddle
	{
		 get { } //Length: 260
	}

	private Vector3 Through
	{
		 get { } //Length: 156
	}

	private static GillaDoorCut() { }

	public GillaDoorCut() { }

	public void Begin(GillaCorpse c, int seed, Along along, GillaDoor door, bool sawn = null) { }

	private void Bleed(float edge) { }

	private void Counted() { }

	private float Edge() { }

	private void Frame(GillaCorpse c) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void FreshCounts() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void FreshTurns() { }

	[CompilerGenerated]
	public static int get_Cutting() { }

	public static bool get_MayGoMiddle() { }

	private Vector3 get_Through() { }

	private void GoMiddle() { }

	private void Hold(GillaCorpse half, int i) { }

	private void LetGo() { }

	private void OnDestroy() { }

	private void Own() { }

	private void Place(GillaCorpse half, int i, float k, float side) { }

	private bool Ready() { }

	private void SawnBleed() { }

	[CompilerGenerated]
	private static void set_Cutting(int value) { }

	private void Update() { }

}

