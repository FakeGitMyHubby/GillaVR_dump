//Type is in global namespace

public class CosmeticWearer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<SkinnedMeshRenderer> <>9__74_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <WearSuit>b__74_0(SkinnedMeshRenderer p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public Entry e; //Field offset: 0x10

		public <>c__DisplayClass62_0() { }

		internal bool <OverTheEyes>b__0(string w) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		public CosmeticSkin info; //Field offset: 0x10
		public int i; //Field offset: 0x18
		public Predicate<SkinnedMeshRenderer> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass74_0() { }

		internal bool <WearSuit>b__1(SkinnedMeshRenderer p) { }

	}

	private class Part
	{
		public Transform t; //Field offset: 0x10
		public Quaternion rest; //Field offset: 0x18
		public Vector3 tip; //Field offset: 0x28
		public Vector3 lastTip; //Field offset: 0x34
		public Vector3 vel; //Field offset: 0x40
		public Vector3 lastVel; //Field offset: 0x4C
		public Vector3 acc; //Field offset: 0x58
		public Vector3 angle; //Field offset: 0x64
		public Vector3 speed; //Field offset: 0x70

		public Part() { }

	}

	private const float EarsOut = null; //Field offset: 0x0
	private const float EarEase = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x0
	private static readonly string[] OverEyes; //Field offset: 0x8
	private static readonly CosmeticSlot[] Stains; //Field offset: 0x10
	private static readonly Vector4 EarZone; //Field offset: 0x18
	private static readonly Vector3 EarRoot; //Field offset: 0x28
	private static readonly Vector3 EarKeep; //Field offset: 0x34
	private static readonly Dictionary<Mesh, Mesh> tuckedOf; //Field offset: 0x40
	private static readonly Dictionary<Mesh, Mesh> untuckedOf; //Field offset: 0x48
	[Tooltip("Wears what you're wearing (Cosmetics), for your own ape; else whoever owns it calls Show.")]
	public bool local; //Field offset: 0x20
	[Tooltip("Wears only the skin (your first-person body).")]
	public bool skinOnly; //Field offset: 0x21
	private Dismemberment body; //Field offset: 0x28
	private SkinnedMeshRenderer skin; //Field offset: 0x30
	private SkinnedMeshRenderer eyes; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"suit", "under"})]
	private readonly List<ValueTuple<SkinnedMeshRenderer, Renderer>> suits; //Field offset: 0x40
	private int eyeSlot; //Field offset: 0x48
	private Transform headBone; //Field offset: 0x50
	private Transform spineBone; //Field offset: 0x58
	private Transform handL; //Field offset: 0x60
	private Transform handR; //Field offset: 0x68
	private Transform knucklesL; //Field offset: 0x70
	private readonly byte[] ids; //Field offset: 0x78
	private readonly List<GameObject>[] worn; //Field offset: 0x80
	private readonly List<Renderer> onHead; //Field offset: 0x88
	private bool headChanged; //Field offset: 0x90
	private MaterialPropertyBlock eyeBlock; //Field offset: 0x98
	private MaterialPropertyBlock furBlock; //Field offset: 0xA0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bone", "rest"})]
	private readonly List<ValueTuple<Transform, Vector3>> eyeBones; //Field offset: 0xA8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"r", "slot"})]
	private readonly List<ValueTuple<Renderer, int>> furSlots; //Field offset: 0xB0
	private readonly Dictionary<Renderer, Material[]> beforeSkin; //Field offset: 0xB8
	private CosmeticSkin look; //Field offset: 0xC0
	private Material eyeBefore; //Field offset: 0xC8
	private Material bloodBefore; //Field offset: 0xD0
	private Material eyeMat; //Field offset: 0xD8
	private Texture2D eyeTex; //Field offset: 0xE0
	private float eyeSize; //Field offset: 0xE8
	private float eyeOut; //Field offset: 0xEC
	private ApeColor colour; //Field offset: 0xF0
	private Color shownFur; //Field offset: 0xF8
	private bool earsTucked; //Field offset: 0x108
	private CosmeticToy toy; //Field offset: 0x110
	private int toyState; //Field offset: 0x118
	private Transform toyLeft; //Field offset: 0x120
	private Transform toyRight; //Field offset: 0x128
	private Vector3 toyFromPos; //Field offset: 0x130
	private Quaternion toyFromRot; //Field offset: 0x13C
	private Quaternion toyRest; //Field offset: 0x14C
	private float toyHome; //Field offset: 0x15C
	private float toyPop; //Field offset: 0x160
	private bool toyOnBody; //Field offset: 0x164
	private bool toyWasAway; //Field offset: 0x165
	[CompilerGenerated]
	private ApeFace <Face>k__BackingField; //Field offset: 0x168
	public Func<bool> backHidden; //Field offset: 0x170
	private readonly List<GameObject> hiddenBack; //Field offset: 0x178

	public bool CoversEyes
	{
		 get { } //Length: 204
	}

	public ApeFace Face
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	private bool ShutsMouth
	{
		 get { } //Length: 128
	}

	private static CosmeticWearer() { }

	public CosmeticWearer() { }

	private void Attach(GameObject go, Transform bone) { }

	private void Awake() { }

	public bool BackFrame(out Vector3 at, out Quaternion turn, out float scale) { }

	public bool BackFrame(out Vector3 at, out Quaternion turn) { }

	public static Mesh EarsTucked(Mesh head) { }

	private void Eyes() { }

	private ApeColor FindColour() { }

	public bool get_CoversEyes() { }

	[CompilerGenerated]
	public ApeFace get_Face() { }

	private bool get_ShutsMouth() { }

	private static void Gone(GameObject go) { }

	private void HideBack(bool hide) { }

	public void HoldToy(int state, Transform left, Transform right) { }

	public byte In(CosmeticSlot slot) { }

	private void KeepEars() { }

	private void KeepSkin() { }

	private void LateUpdate() { }

	private static void Layer(GameObject go, int layer) { }

	public static Quaternion OnBone(SkinnedMeshRenderer skin, Transform bone) { }

	private void OnDestroy() { }

	public static Quaternion OnHead(SkinnedMeshRenderer skin, Transform head) { }

	private void OnTorn(ApePart part, GameObject piece) { }

	private void Over(SkinnedMeshRenderer under, string name, Mesh mesh, Material[] materials) { }

	public static bool OverTheEyes(Entry e) { }

	private void PoseToy(float dt) { }

	public void Put(CosmeticSlot slot, byte id, bool again = null) { }

	private void PutBack() { }

	[CompilerGenerated]
	private void set_Face(ApeFace value) { }

	public void Show(byte head, byte face) { }

	public void Show(byte[] bySlot) { }

	private void Skin(Entry e) { }

	public void Stainable(List<ValueTuple<string, Renderer, Mesh>> into) { }

	private void Tint() { }

	public bool TopOfHead(out float top) { }

	private bool TornFor(string fx) { }

	public static void TuckEars(Vector3[] v, float scale) { }

	private static bool Tucked(Mesh head) { }

	private Material Unwounded(Material m) { }

	private void Update() { }

	private void WearSuit(CosmeticSkin info) { }

	[IteratorStateMachine(typeof(<Worn>d__58))]
	public IEnumerable<GameObject> Worn() { }

}

