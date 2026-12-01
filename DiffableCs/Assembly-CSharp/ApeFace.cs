//Type is in global namespace

public class ApeFace : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<ValueTuple<SkinnedMeshRenderer, int, int>> <>9__82_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Follow>b__82_0(ValueTuple<SkinnedMeshRenderer, int, int> a) { }

	}

	private sealed class <>c__DisplayClass81_0
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		internal bool <Start>b__0(ValueTuple<SkinnedMeshRenderer, int, int> a) { }

	}

	private sealed class <>c__DisplayClass82_0
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10

		public <>c__DisplayClass82_0() { }

		internal bool <Follow>b__1(ValueTuple<SkinnedMeshRenderer, int, int> a) { }

	}

	public enum CosmeticSlot : int
	{
		Head = null,
		Face = null,
		Eyes = null,
		Body = null,
		Hands = null,
		Back = null,
		Skin = null,
		Toy = null,
		Mouth = null,
	}

	private static readonly List<ApeFace> all; //Field offset: 0x0
	private static readonly int BaseMapST; //Field offset: 0x8
	private static readonly Color VeinGlow; //Field offset: 0xC
	private static readonly Dictionary<string, ValueTuple<float, bool>> EyeWhites; //Field offset: 0x20
	private static readonly int BaseMapId; //Field offset: 0x28
	private static readonly int BaseColorId; //Field offset: 0x2C
	private static readonly int EmissionColorId; //Field offset: 0x30
	private static readonly int EmissionMapId; //Field offset: 0x34
	private static Material veinMaterial; //Field offset: 0x38
	private static Texture veinGlowMap; //Field offset: 0x40
	private static bool veinMaterialTried; //Field offset: 0x48
	public static float VeinsForTest; //Field offset: 0x4C
	public SkinnedMeshRenderer face; //Field offset: 0x20
	public Transform head; //Field offset: 0x28
	public Transform eyeL; //Field offset: 0x30
	public Transform eyeR; //Field offset: 0x38
	public MicLevel mic; //Field offset: 0x40
	public float externalLevel; //Field offset: 0x48
	public float screamFrom; //Field offset: 0x4C
	public float wobble; //Field offset: 0x50
	public float openSpeed; //Field offset: 0x54
	public float closeSpeed; //Field offset: 0x58
	public float screamEyes; //Field offset: 0x5C
	public float shake; //Field offset: 0x60
	public float shakeSpeed; //Field offset: 0x64
	public float pupilReach; //Field offset: 0x68
	public int playerId; //Field offset: 0x6C
	public float lookRange; //Field offset: 0x70
	public float maxEyeAngle; //Field offset: 0x74
	public float eyeSpeed; //Field offset: 0x78
	private readonly List<ValueTuple<SkinnedMeshRenderer, int, int>> alongWith; //Field offset: 0x80
	private int mouthIdx; //Field offset: 0x88
	private int screamIdx; //Field offset: 0x8C
	private int eyeSlot; //Field offset: 0x90
	private float mouth; //Field offset: 0x94
	private float scream; //Field offset: 0x98
	private float swellShown; //Field offset: 0x9C
	private float shapeGrowth; //Field offset: 0xA0
	private float mouthShown; //Field offset: 0xA4
	private float screamShown; //Field offset: 0xA8
	private Quaternion restL; //Field offset: 0xAC
	private Quaternion restR; //Field offset: 0xBC
	private Vector3 gazeL; //Field offset: 0xCC
	private Vector3 gazeR; //Field offset: 0xD8
	private Vector3 sideL; //Field offset: 0xE4
	private Vector3 sideR; //Field offset: 0xF0
	private Vector3 baseL; //Field offset: 0xFC
	private Vector3 baseR; //Field offset: 0x108
	private Vector3 setL; //Field offset: 0x114
	private Vector3 setR; //Field offset: 0x120
	private Vector3 placeL; //Field offset: 0x12C
	private Vector3 placeR; //Field offset: 0x138
	private Vector3 growL; //Field offset: 0x144
	private Vector3 growR; //Field offset: 0x150
	private bool held; //Field offset: 0x15C
	private MaterialPropertyBlock eyeBlock; //Field offset: 0x160
	private bool ready; //Field offset: 0x168
	private bool <MouthShut>k__BackingField; //Field offset: 0x169
	private bool <EyesCovered>k__BackingField; //Field offset: 0x16A
	private bool <Mimic>k__BackingField; //Field offset: 0x16B
	private float <EyesOut>k__BackingField; //Field offset: 0x16C
	private Transform nearestHead; //Field offset: 0x170
	private float nearestAt; //Field offset: 0x178
	private Vector4 eyeST; //Field offset: 0x17C
	private SkinnedMeshRenderer veins; //Field offset: 0x190
	private Mesh veinMesh; //Field offset: 0x198
	private Mesh veinMeshOf; //Field offset: 0x1A0
	private ValueTuple<int, int>[] veinShapes; //Field offset: 0x1A8
	private MaterialPropertyBlock veinBlock; //Field offset: 0x1B0
	private MaterialPropertyBlock eyeRead; //Field offset: 0x1B8
	private readonly List<Material> eyeMats; //Field offset: 0x1C0
	private float veinsAt; //Field offset: 0x1C8
	private float <VeinsShown>k__BackingField; //Field offset: 0x1CC

	public bool EyesCovered
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float EyesOut
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Mimic
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float MouthShown
	{
		 get { } //Length: 8
	}

	public bool MouthShut
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float Scream
	{
		 get { } //Length: 24
	}

	public float ScreamShown
	{
		 get { } //Length: 8
	}

	public float Talk
	{
		 get { } //Length: 24
	}

	public SkinnedMeshRenderer VeinsLayer
	{
		 get { } //Length: 8
	}

	public float VeinsShown
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static ApeFace() { }

	public ApeFace() { }

	private void Aim(Transform eye, Quaternion rest, Vector3 gaze, Vector3 side, Transform target, float dt) { }

	private Transform ClosestOtherHead() { }

	private static void DestroyThing(Object o) { }

	public void DropVeins() { }

	private static float EyeGrowth(SkinnedMeshRenderer smr, int shape, Transform eyeBone, out Vector3 from) { }

	private static Mesh EyesOnly(Mesh source, int slot, out ValueTuple<int, int>[] shapes) { }

	public void Follow(GameObject piece) { }

	public bool Follows(SkinnedMeshRenderer skin) { }

	public bool get_EyesCovered() { }

	public float get_EyesOut() { }

	public bool get_Mimic() { }

	public float get_MouthShown() { }

	public bool get_MouthShut() { }

	public float get_Scream() { }

	public float get_ScreamShown() { }

	public float get_Talk() { }

	public SkinnedMeshRenderer get_VeinsLayer() { }

	public float get_VeinsShown() { }

	public static bool Held(Transform bone, out Vector3 place, out Vector3 scale) { }

	private void Hold(float open) { }

	private static void HoldOne(Transform eye, ref Vector3 size, ref Vector3 set, Vector3 place, Vector3 from, float k) { }

	private void LateUpdate() { }

	private bool MakeVeins() { }

	private Transform NearestHeadSoon() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Pupils(float total) { }

	public void set_EyesCovered(bool value) { }

	public void set_EyesOut(float value) { }

	public void set_Mimic(bool value) { }

	public void set_MouthShut(bool value) { }

	private void set_VeinsShown(float value) { }

	private void Start() { }

	private void Swell(float k, float total) { }

	private static Quaternion TurnedOut(Vector3 gaze, Vector3 side, float degrees) { }

	public Vector3 Unswelled(Transform eye) { }

	private void Veins() { }

	public void VeinsNow(float strength) { }

	private float WhiteFrom(out bool dark) { }

}

