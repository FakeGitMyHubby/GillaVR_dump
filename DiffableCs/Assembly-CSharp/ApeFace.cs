//Type is in global namespace

[DefaultExecutionOrder(200)]
public class ApeFace : MonoBehaviour
{
	private static readonly List<ApeFace> all; //Field offset: 0x0
	private static readonly int BaseMapST; //Field offset: 0x8
	[Header("Model")]
	public SkinnedMeshRenderer face; //Field offset: 0x20
	public Transform head; //Field offset: 0x28
	public Transform eyeL; //Field offset: 0x30
	public Transform eyeR; //Field offset: 0x38
	[Header("Voice")]
	[Tooltip("The local player's mic. Leave empty on remote players / NPCs and set ExternalLevel instead.")]
	public MicLevel mic; //Field offset: 0x40
	[Range(0, 1)]
	public float externalLevel; //Field offset: 0x48
	[Range(0, 1)]
	[Tooltip("Voice level (0..1) where the scream starts to take over.")]
	public float screamFrom; //Field offset: 0x4C
	[Range(0, 1)]
	[Tooltip("How much the mouth flaps on its own while talking (the funny part).")]
	public float wobble; //Field offset: 0x50
	public float openSpeed; //Field offset: 0x54
	public float closeSpeed; //Field offset: 0x58
	[Header("Scream (user 11-04: \"make the eyes scale more... the white part of the eye scales, not the pupil... have the mouth shake a little like Animal Company does\")")]
	[Tooltip("How much bigger again the eyeballs swell at a full scream (on top of the Scream shape's own, about 1.45 times); their pupils stay the size they were. Not behind glasses (EyesCovered): there they keep their size.")]
	public float screamEyes; //Field offset: 0x5C
	[Tooltip("How far the mouth shakes on a scream (a share of its opening), and how fast.")]
	public float shake; //Field offset: 0x60
	[Tooltip("How far the mouth shakes on a scream (a share of its opening), and how fast.")]
	public float shakeSpeed; //Field offset: 0x64
	[Tooltip("The pupil's size on the eye texture: how far down it the black reaches from the top (BludApe_Eye: 0.234).")]
	public float pupilReach; //Field offset: 0x68
	[Header("Eyes")]
	[Tooltip("Avatars with the same id are the same player (your first-person body and your mirror copy) - they never stare at each other.")]
	public int playerId; //Field offset: 0x6C
	public float lookRange; //Field offset: 0x70
	public float maxEyeAngle; //Field offset: 0x74
	public float eyeSpeed; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"skin", "mouth", "scream"})]
	private readonly List<ValueTuple<SkinnedMeshRenderer, int, int>> alongWith; //Field offset: 0x80
	private int mouthIdx; //Field offset: 0x88
	private int screamIdx; //Field offset: 0x8C
	private int eyeSlot; //Field offset: 0x90
	private float mouth; //Field offset: 0x94
	private float scream; //Field offset: 0x98
	private float swellShown; //Field offset: 0x9C
	private float shapeGrowth; //Field offset: 0xA0
	private Quaternion restL; //Field offset: 0xA4
	private Quaternion restR; //Field offset: 0xB4
	private Vector3 gazeL; //Field offset: 0xC4
	private Vector3 gazeR; //Field offset: 0xD0
	private Vector3 sideL; //Field offset: 0xDC
	private Vector3 sideR; //Field offset: 0xE8
	private Vector3 baseL; //Field offset: 0xF4
	private Vector3 baseR; //Field offset: 0x100
	private Vector3 setL; //Field offset: 0x10C
	private Vector3 setR; //Field offset: 0x118
	private Vector3 placeL; //Field offset: 0x124
	private Vector3 placeR; //Field offset: 0x130
	private Vector3 growL; //Field offset: 0x13C
	private Vector3 growR; //Field offset: 0x148
	private bool held; //Field offset: 0x154
	private MaterialPropertyBlock eyeBlock; //Field offset: 0x158
	private bool ready; //Field offset: 0x160
	[CompilerGenerated]
	private bool <MouthShut>k__BackingField; //Field offset: 0x161
	[CompilerGenerated]
	private bool <EyesCovered>k__BackingField; //Field offset: 0x162
	[CompilerGenerated]
	private float <EyesOut>k__BackingField; //Field offset: 0x164

	public bool EyesCovered
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float EyesOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool MouthShut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float Scream
	{
		 get { } //Length: 24
	}

	public float Talk
	{
		 get { } //Length: 24
	}

	private static ApeFace() { }

	public ApeFace() { }

	private void Aim(Transform eye, Quaternion rest, Vector3 gaze, Vector3 side, Transform target, float dt) { }

	private Transform ClosestOtherHead() { }

	private static float EyeGrowth(SkinnedMeshRenderer smr, int shape, Transform eyeBone, out Vector3 from) { }

	[CompilerGenerated]
	public bool get_EyesCovered() { }

	[CompilerGenerated]
	public float get_EyesOut() { }

	[CompilerGenerated]
	public bool get_MouthShut() { }

	public float get_Scream() { }

	public float get_Talk() { }

	public static bool Held(Transform bone, out Vector3 place, out Vector3 scale) { }

	private void Hold(float open) { }

	private static void HoldOne(Transform eye, ref Vector3 size, ref Vector3 set, Vector3 place, Vector3 from, float k) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Pupils(float total) { }

	[CompilerGenerated]
	public void set_EyesCovered(bool value) { }

	[CompilerGenerated]
	public void set_EyesOut(float value) { }

	[CompilerGenerated]
	public void set_MouthShut(bool value) { }

	private void Start() { }

	private void Swell(float k, float total) { }

	private static Quaternion TurnedOut(Vector3 gaze, Vector3 side, float degrees) { }

	public Vector3 Unswelled(Transform eye) { }

}

