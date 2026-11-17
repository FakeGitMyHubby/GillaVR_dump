//Type is in global namespace

public class GillaPieceId : MonoBehaviour
{
	public static readonly Dictionary<PieceKey, GillaPieceId> Out; //Field offset: 0x0
	internal const int NotHeld = null; //Field offset: 0x0
	public static readonly List<GillaPieceId> All; //Field offset: 0x8
	public PieceKey key; //Field offset: 0x20
	public GillaCorpse body; //Field offset: 0x30
	public float bornAt; //Field offset: 0x38
	private Collider[] colliders; //Field offset: 0x40
	internal int heldBy; //Field offset: 0x48
	internal bool heldRight; //Field offset: 0x4C
	internal Vector3 heldPos; //Field offset: 0x50
	internal Quaternion heldRot; //Field offset: 0x5C

	public Collider[] Colliders
	{
		 get { } //Length: 112
	}

	public bool Held
	{
		 get { } //Length: 20
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"by", "right"})]
	public ValueTuple<int, bool> HeldIn
	{
		 get { } //Length: 100
	}

	public bool OnItsOwn
	{
		 get { } //Length: 200
	}

	private static GillaPieceId() { }

	public GillaPieceId() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public Collider[] get_Colliders() { }

	public bool get_Held() { }

	public ValueTuple<int, bool> get_HeldIn() { }

	public bool get_OnItsOwn() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Set(PieceKey k, GillaCorpse of) { }

}

