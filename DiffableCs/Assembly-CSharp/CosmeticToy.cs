//Type is in global namespace

public class CosmeticToy : MonoBehaviour
{
	private const float PalmSkin = null; //Field offset: 0x0
	public static readonly Vector3 FingersInHand; //Field offset: 0x0
	private const float IntoPalm = null; //Field offset: 0x0
	public static readonly Vector3 HeadInHand; //Field offset: 0xC
	public ToyKind kind; //Field offset: 0x20
	[Tooltip("Where a hand holds it: the middle of the hand goes here, the hand's forward along its forward, its up along its up.")]
	public Transform grip; //Field offset: 0x28
	[Tooltip("The bit you reach for while it's on you (none: the grip).")]
	public Transform grab; //Field offset: 0x30
	[Tooltip("How near (m) a hand must come to that bit to take it.")]
	public float reach; //Field offset: 0x38

	public Vector3 GrabPoint
	{
		 get { } //Length: 184
	}

	private static CosmeticToy() { }

	public CosmeticToy() { }

	public static float Elastic(float t) { }

	public Vector3 get_GrabPoint() { }

	public void PoseAt(Vector3 at, Quaternion turn) { }

	public void PoseIn(Transform hand, float palmSide = null) { }

	public void Sit(Vector3 at, Vector3 behind) { }

}

