//Type is in global namespace

[DefaultExecutionOrder(50)]
public class TornArm : MonoBehaviour
{
	public const int Upper = null; //Field offset: 0x0
	public const int Fore = null; //Field offset: 0x0
	public const int Palm = null; //Field offset: 0x0
	public const int Links = null; //Field offset: 0x0
	private const float Jumped = null; //Field offset: 0x0
	private const float Trailing = null; //Field offset: 0x0
	private const float Rolls = null; //Field offset: 0x0
	private static readonly Dictionary<Mesh, bool[]> skinnedOn; //Field offset: 0x0
	private readonly Transform[] links; //Field offset: 0x20
	private readonly Rigidbody[] bodies; //Field offset: 0x28
	private readonly CapsuleCollider[] shapes; //Field offset: 0x30
	private readonly float[] middles; //Field offset: 0x38
	private readonly Dictionary<Transform, Transform> copied; //Field offset: 0x40
	private SkinnedMeshRenderer skin; //Field offset: 0x48
	private int held; //Field offset: 0x50
	private int heldBy; //Field offset: 0x54
	private bool heldRight; //Field offset: 0x58
	private Vector3 heldAt; //Field offset: 0x5C
	private Quaternion heldTurned; //Field offset: 0x68
	private float heldRoll; //Field offset: 0x78
	private Vector3 hingeOnUpper; //Field offset: 0x7C
	private Vector3 hingeOnFore; //Field offset: 0x88
	[CompilerGenerated]
	private TornPiece <Piece>k__BackingField; //Field offset: 0x98

	public Transform HeldLink
	{
		 get { } //Length: 56
	}

	public bool InHand
	{
		 get { } //Length: 16
	}

	public Vector3 MiddleNow
	{
		 get { } //Length: 180
	}

	public TornPiece Piece
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Bounds WorldBox
	{
		 get { } //Length: 680
	}

	private static TornArm() { }

	public TornArm() { }

	private void AddLink(int i, Transform t, Vector3 at, Quaternion turned, float size, float length, float radius, float mass, Vector3 going, Vector3 spin, Vector3 about) { }

	public void AddMeshes(List<MeshFilter> to) { }

	public void CopyMaterials(Func<Material[], Material[]> copies) { }

	private Transform CopyUnderHand(Transform bone) { }

	public Transform get_HeldLink() { }

	public bool get_InHand() { }

	public Vector3 get_MiddleNow() { }

	[CompilerGenerated]
	public TornPiece get_Piece() { }

	public Bounds get_WorldBox() { }

	public void Hold(int link, int by, bool right, Vector3 pos, Quaternion rot) { }

	public void Ignore(Collider other) { }

	private void LateUpdate() { }

	public void LetGo(Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin) { }

	public Transform Link(int i) { }

	public static TornArm Make(SkinnedMeshRenderer from, string name, bool left, Material[] materials, Vector3 front, Vector3 going, Vector3 spin) { }

	public Vector3 MiddleOf(int i) { }

	public int Nearest(Vector3 at, out float away) { }

	private void OnDestroy() { }

	public void OutOfDoors() { }

	public void Place(int link, Vector3 at, Quaternion rot) { }

	private void Put(int link, Vector3 at, Quaternion turned) { }

	private Quaternion Rolled(Quaternion turned, float dt) { }

	[CompilerGenerated]
	private void set_Piece(TornPiece value) { }

	public Collider Shape(int i) { }

	private static float Size(Transform bone) { }

	private void Skin(SkinnedMeshRenderer from, Transform[] bones, Transform end, Material[] materials, float sizeUp, float reach) { }

	private static bool[] SkinnedOn(Mesh mesh) { }

	public void TakeGore(Transform gore, Transform on) { }

	private void Update() { }

}

