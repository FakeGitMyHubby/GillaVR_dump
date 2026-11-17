//Type is in global namespace

public class GillaBloodied : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public ApePart part; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal bool <OnTorn>b__0(Part p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_1
	{
		public Sheet fading; //Field offset: 0x10

		public <>c__DisplayClass39_1() { }

		internal void <Pump>b__2(Task _) { }

	}

	private static readonly int MapId; //Field offset: 0x0
	private const int Fur = null; //Field offset: 0x0
	private static MaterialPropertyBlock block; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"key", "renderer", "mesh"})]
	private static readonly List<ValueTuple<string, Renderer, Mesh>> wornNow; //Field offset: 0x10
	private static Material overlay; //Field offset: 0x18
	private static bool overlayLooked; //Field offset: 0x20
	private Dismemberment body; //Field offset: 0x20
	private DismemberGroup group; //Field offset: 0x28
	private SkinnedMeshRenderer[] skins; //Field offset: 0x30
	private Transform[][] bonesOf; //Field offset: 0x38
	private Sheet sheet; //Field offset: 0x40
	private float nextShow; //Field offset: 0x48
	private CosmeticWearer wearer; //Field offset: 0x50
	private readonly Dictionary<string, Sheet> wornSheets; //Field offset: 0x58

	private bool HasWorn
	{
		 get { } //Length: 92
	}

	public Sheet Sheet
	{
		 get { } //Length: 8
	}

	public bool Showing
	{
		 get { } //Length: 324
	}

	private static GillaBloodied() { }

	public GillaBloodied() { }

	public static void CarryOver(Renderer from, Renderer to) { }

	public void Clear() { }

	private void Find() { }

	private bool get_HasWorn() { }

	public Sheet get_Sheet() { }

	public bool get_Showing() { }

	public void Hit(Vector3 at, float radius, Stuff stuff) { }

	private void LetGo(bool drawn) { }

	private void NoneWorn() { }

	public static GillaBloodied On(Dismemberment copy) { }

	public static GillaBloodied OnBody(GameObject body) { }

	private void OnDestroy() { }

	private void OnTorn(ApePart part, GameObject piece) { }

	private void OnWorn(Job j) { }

	private static bool Overlay() { }

	private GillaBloodied Painter() { }

	private List<Piece> Pieces() { }

	private static bool SameBones(Transform[] x, Transform[] y) { }

	public void Scratch(Vector3 at, Vector3 to, float width) { }

	private void Send(Job j) { }

	private void Share() { }

	private void Show(Sheet s) { }

	private void ShowWorn() { }

	public void Splash(Vector3 from, float reach, float strength) { }

	private void Update() { }

}

