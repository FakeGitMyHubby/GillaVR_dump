//Type is in global namespace

public class ApeAvatarDriver : MonoBehaviour
{
	public Transform headTarget; //Field offset: 0x20
	public Transform leftHandTarget; //Field offset: 0x28
	public Transform rightHandTarget; //Field offset: 0x30
	public Transform headBone; //Field offset: 0x38
	public Transform eyeL; //Field offset: 0x40
	public Transform eyeR; //Field offset: 0x48
	public Transform upperArmL; //Field offset: 0x50
	public Transform forearmL; //Field offset: 0x58
	public Transform handL; //Field offset: 0x60
	public Transform upperArmR; //Field offset: 0x68
	public Transform forearmR; //Field offset: 0x70
	public Transform handR; //Field offset: 0x78
	public Transform indexL; //Field offset: 0x80
	public Transform pinkieL; //Field offset: 0x88
	public Transform indexR; //Field offset: 0x90
	public Transform pinkieR; //Field offset: 0x98
	public float eyeBack; //Field offset: 0xA0
	public float turnSmoothing; //Field offset: 0xA4
	public float bodyTiltFollow; //Field offset: 0xA8
	public bool turnHeld; //Field offset: 0xAC
	public bool rigid; //Field offset: 0xAD
	public float maxStretch; //Field offset: 0xB0
	public float elbowFollowsHand; //Field offset: 0xB4
	public float forearmTwist; //Field offset: 0xB8
	public float handScale; //Field offset: 0xBC
	public float handPitch; //Field offset: 0xC0
	public float gripDepth; //Field offset: 0xC4
	public float handDepth; //Field offset: 0xC8
	public Vector3 handRotTrimL; //Field offset: 0xCC
	public Vector3 handRotTrimR; //Field offset: 0xD8
	public Vector3 palmSurfaceL; //Field offset: 0xE4
	public Vector3 palmSurfaceR; //Field offset: 0xF0
	private Vector3 headOffset; //Field offset: 0xFC
	private Quaternion headRotOffset; //Field offset: 0x108
	private Quaternion handOffsetL; //Field offset: 0x118
	private Quaternion handOffsetR; //Field offset: 0x128
	private Vector3 palmLocalL; //Field offset: 0x138
	private Vector3 palmLocalR; //Field offset: 0x144
	private Vector3 palmDirL; //Field offset: 0x150
	private Vector3 palmDirR; //Field offset: 0x15C
	private Quaternion restUpperL; //Field offset: 0x168
	private Quaternion restLowerL; //Field offset: 0x178
	private Quaternion restHandL; //Field offset: 0x188
	private Quaternion restUpperR; //Field offset: 0x198
	private Quaternion restLowerR; //Field offset: 0x1A8
	private Quaternion restHandR; //Field offset: 0x1B8
	private Vector3 restLowerPosL; //Field offset: 0x1C8
	private Vector3 restLowerPosR; //Field offset: 0x1D4
	private Vector3 restHandPosL; //Field offset: 0x1E0
	private Vector3 restHandPosR; //Field offset: 0x1EC
	private Vector3 restUpperScaleL; //Field offset: 0x1F8
	private Vector3 restUpperScaleR; //Field offset: 0x204
	private Vector3 restLowerScaleL; //Field offset: 0x210
	private Vector3 restLowerScaleR; //Field offset: 0x21C
	private int axisL; //Field offset: 0x228
	private int axisR; //Field offset: 0x22C
	private Vector3 poleL; //Field offset: 0x230
	private Vector3 poleR; //Field offset: 0x23C
	private float twistL; //Field offset: 0x248
	private float twistR; //Field offset: 0x24C
	private float yaw; //Field offset: 0x250
	private float headYaw; //Field offset: 0x254
	private Quaternion tilt; //Field offset: 0x258
	private bool ready; //Field offset: 0x268

	public float BodyYaw
	{
		 get { } //Length: 8
	}

	public ApeAvatarDriver() { }

	private void Awake() { }

	private void CalibrateHand(Transform hand, Transform index1, Transform pinkie1, float palmSide, Vector3 surface, out Quaternion offset, out Vector3 palmLocal, out Vector3 palmDir) { }

	private static int DominantAxis(Vector3 v) { }

	private void DriveArm(Transform upper, Transform lower, Transform end, Transform target, Quaternion restUpper, Quaternion restLower, Quaternion restHand, Vector3 restLowerPos, Vector3 restHandPos, Vector3 restUpperScale, Vector3 restLowerScale, Quaternion handOffset, Vector3 trim, Vector3 palmLocal, Vector3 palmDir, float side, int axis, Quaternion body, ref Vector3 pole, ref float twist) { }

	public float get_BodyYaw() { }

	public static void HandFrame(Transform hand, Transform index1, Transform pinkie1, bool left, out Vector3 finger, out Vector3 palm, out Vector3 knuckles) { }

	private void LateUpdate() { }

	private static Vector3 ScaleAlong(Vector3 scale, int axis, float s) { }

	public static void SolveTwoBone(Transform upper, Transform lower, Transform end, Vector3 target, Vector3 pole) { }

	private void Start() { }

	public static float TwistAngle(Quaternion q, Vector3 axis) { }

	private static float Unwrap(float angle, float last) { }

}

