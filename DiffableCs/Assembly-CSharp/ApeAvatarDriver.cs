//Type is in global namespace

[DefaultExecutionOrder(100)]
public class ApeAvatarDriver : MonoBehaviour
{
	public const float HeldNeckTwist = null; //Field offset: 0x0
	[Header("Targets (tracked transforms)")]
	public Transform headTarget; //Field offset: 0x20
	public Transform leftHandTarget; //Field offset: 0x28
	public Transform rightHandTarget; //Field offset: 0x30
	[Header("Bones")]
	public Transform headBone; //Field offset: 0x38
	public Transform eyeL; //Field offset: 0x40
	public Transform eyeR; //Field offset: 0x48
	public Transform upperArmL; //Field offset: 0x50
	public Transform forearmL; //Field offset: 0x58
	public Transform handL; //Field offset: 0x60
	public Transform upperArmR; //Field offset: 0x68
	public Transform forearmR; //Field offset: 0x70
	public Transform handR; //Field offset: 0x78
	[Tooltip("Knuckle bones (index1 / pinkie1) - they tell the driver which way each hand points.")]
	public Transform indexL; //Field offset: 0x80
	[Tooltip("Knuckle bones (index1 / pinkie1) - they tell the driver which way each hand points.")]
	public Transform pinkieL; //Field offset: 0x88
	[Tooltip("Knuckle bones (index1 / pinkie1) - they tell the driver which way each hand points.")]
	public Transform indexR; //Field offset: 0x90
	[Tooltip("Knuckle bones (index1 / pinkie1) - they tell the driver which way each hand points.")]
	public Transform pinkieR; //Field offset: 0x98
	[Header("Fit")]
	[Tooltip("The camera sits this far behind the eyes, inside the head.")]
	public float eyeBack; //Field offset: 0xA0
	[Tooltip("How quickly the body turns to face where you look.")]
	public float turnSmoothing; //Field offset: 0xA4
	[Range(0, 1)]
	[Tooltip("How much the body tips and tilts with your head. 1 = attached to it (Big Scary): look down and the body swings with you. 0 = it only turns (Gorilla Tag): look down and you see your chest.")]
	public float bodyTiltFollow; //Field offset: 0xA8
	public bool turnHeld; //Field offset: 0xAC
	[Tooltip("Longest the upper arm may stretch to reach a controller (x its own length).")]
	public float maxStretch; //Field offset: 0xB0
	[Range(0, 1)]
	[Tooltip("How far the elbow swings toward the hand's little-finger side as the hand turns, 0..1. A real elbow goes out as the palm turns down and in as it turns up; following it keeps the wrist from bending back into the arm.")]
	public float elbowFollowsHand; //Field offset: 0xB4
	[Range(0, 1)]
	[Tooltip("Share of the hand's roll the forearm turns with, 0..1; the wrist takes the rest. All of it at the wrist wrung the skin there thin, like a sweet wrapper, and flipped it the other way past half a turn.")]
	public float forearmTwist; //Field offset: 0xB8
	[Header("Hands")]
	[Tooltip("Size of the hands against the rest of the ape, scaled at the wrist. The setup pass sets it so the hand is a real one's size (GillaSetup.HandLength): at the model's Gorilla Tag size they were far too big.")]
	public float handScale; //Field offset: 0xBC
	[Tooltip("How far a straightened finger points from the controller's grip axis, degrees. The grip pose the controllers report runs through your closed fist, along the handle; on every Quest controller a straightened finger (OpenXR's palm and aim poses) points 60 degrees round from it, toward the front of the controller.")]
	public float handPitch; //Field offset: 0xC0
	[Tooltip("How far the palm's skin sits from the controller's grip centre: half the handle's thickness (1.8 cm on Quest).")]
	public float gripDepth; //Field offset: 0xC4
	[Tooltip("How far the hand's middle sits behind the palm's skin: half the hand's thickness (the setup pass measures it). The locomotion's hand sphere is centred there (gripDepth + this in from the grip), so the hand targets are the hand's middle and the palm's skin goes this far out from them: a hand stops on a surface with its palm or its back against it, not floating.")]
	public float handDepth; //Field offset: 0xC8
	[Tooltip("Extra rotation between controller and hand, degrees (fine-tuning in the headset).")]
	public Vector3 handRotTrimL; //Field offset: 0xCC
	[Tooltip("Extra rotation between controller and hand, degrees (fine-tuning in the headset).")]
	public Vector3 handRotTrimR; //Field offset: 0xD8
	[Header("Rig facts (set by the setup pass)")]
	[Tooltip("The middle of each palm's skin in its hand bone's space, measured from the mesh: it goes against the controller's handle. Zero = estimated from the bones.")]
	public Vector3 palmSurfaceL; //Field offset: 0xE4
	[Header("Rig facts (set by the setup pass)")]
	[Tooltip("The middle of each palm's skin in its hand bone's space, measured from the mesh: it goes against the controller's handle. Zero = estimated from the bones.")]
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

