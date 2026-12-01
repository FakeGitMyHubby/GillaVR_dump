//Type is in global namespace

public class CosmeticToy : MonoBehaviour
{
	public static readonly Vector3 FingersInHand; //Field offset: 0x0
	public static readonly Vector3 HeadInHand; //Field offset: 0xC
	private static readonly bool Twirls; //Field offset: 0x18
	public static readonly Vector3 GuardOnFinger; //Field offset: 0x1C
	public ToyKind kind; //Field offset: 0x20
	public Transform grip; //Field offset: 0x28
	public Transform grab; //Field offset: 0x30
	public float reach; //Field offset: 0x38
	public Transform spin; //Field offset: 0x40
	public bool onArm; //Field offset: 0x48
	private float twirlTotal; //Field offset: 0x4C
	private float twirlSpeed; //Field offset: 0x50
	private float slide; //Field offset: 0x54
	private float catchAt; //Field offset: 0x58
	private bool finishing; //Field offset: 0x5C
	private Transform heldBy; //Field offset: 0x60
	private float heldSide; //Field offset: 0x68

	public Vector3 FingerPoint
	{
		 get { } //Length: 436
	}

	public Vector3 GrabPoint
	{
		 get { } //Length: 184
	}

	public float GripCurl
	{
		 get { } //Length: 28
	}

	public float GripOut
	{
		 get { } //Length: 64
	}

	public bool Gripped
	{
		 get { } //Length: 44
	}

	public bool LivesInHand
	{
		 get { } //Length: 28
	}

	public float TwirlAngle
	{
		 get { } //Length: 16
	}

	public bool Twirling
	{
		 get { } //Length: 16
	}

	public float TwirlSlide
	{
		 get { } //Length: 8
	}

	public float TwirlTotal
	{
		 get { } //Length: 8
	}

	private static CosmeticToy() { }

	public CosmeticToy() { }

	private Quaternion BallTurn(bool left) { }

	public static float Elastic(float t) { }

	public Vector3 get_FingerPoint() { }

	public Vector3 get_GrabPoint() { }

	public float get_GripCurl() { }

	public float get_GripOut() { }

	public bool get_Gripped() { }

	public bool get_LivesInHand() { }

	public float get_TwirlAngle() { }

	public bool get_Twirling() { }

	public float get_TwirlSlide() { }

	public float get_TwirlTotal() { }

	public Vector3 GripAt(Transform hand, float palmSide) { }

	public void HoldInBones(Transform hand, Transform index1, Transform pinkie1, bool left) { }

	public void PoseAt(Vector3 at, Quaternion turn) { }

	private void PoseBall(Transform hand, float palmSide) { }

	private void PoseGrip(Transform hand, float palmSide) { }

	public void PoseIn(Transform hand, float palmSide = null) { }

	public void PoseTwirl(float angle, float onFinger) { }

	public void Sit(Vector3 at, Vector3 behind) { }

	public bool Twirl(bool on, float dt) { }

}

