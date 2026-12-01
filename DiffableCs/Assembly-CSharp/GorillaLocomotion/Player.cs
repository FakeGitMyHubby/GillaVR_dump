namespace GorillaLocomotion;

public class Player : MonoBehaviour
{
	private static Player _instance; //Field offset: 0x0
	public static readonly HashSet<Collider> GoesInto; //Field offset: 0x8
	private static readonly RaycastHit[] castHits; //Field offset: 0x10
	public SphereCollider headCollider; //Field offset: 0x20
	public CapsuleCollider bodyCollider; //Field offset: 0x28
	public Transform leftHandFollower; //Field offset: 0x30
	public Transform rightHandFollower; //Field offset: 0x38
	public Transform rightHandTransform; //Field offset: 0x40
	public Transform leftHandTransform; //Field offset: 0x48
	private Vector3 lastLeftHandPosition; //Field offset: 0x50
	private Vector3 lastRightHandPosition; //Field offset: 0x5C
	private Vector3 lastHeadPosition; //Field offset: 0x68
	private Rigidbody playerRigidBody; //Field offset: 0x78
	public int velocityHistorySize; //Field offset: 0x80
	public float maxArmLength; //Field offset: 0x84
	public float unStickDistance; //Field offset: 0x88
	public float velocityLimit; //Field offset: 0x8C
	public float maxJumpSpeed; //Field offset: 0x90
	public float jumpMultiplier; //Field offset: 0x94
	public float minimumRaycastDistance; //Field offset: 0x98
	public float defaultSlideFactor; //Field offset: 0x9C
	public float defaultPrecision; //Field offset: 0xA0
	private Vector3[] velocityHistory; //Field offset: 0xA8
	private int velocityIndex; //Field offset: 0xB0
	private Vector3 currentVelocity; //Field offset: 0xB4
	private Vector3 denormalizedVelocityAverage; //Field offset: 0xC0
	private bool jumpHandIsLeft; //Field offset: 0xCC
	private Vector3 lastPosition; //Field offset: 0xD0
	public Vector3 rightHandOffset; //Field offset: 0xDC
	public Vector3 leftHandOffset; //Field offset: 0xE8
	public LayerMask locomotionEnabledLayers; //Field offset: 0xF4
	public bool wasLeftHandTouching; //Field offset: 0xF8
	public bool wasRightHandTouching; //Field offset: 0xF9
	public bool disableMovement; //Field offset: 0xFA
	public bool leftHandDisabled; //Field offset: 0xFB
	public bool rightHandDisabled; //Field offset: 0xFC
	private bool leftWasResting; //Field offset: 0xFD
	private bool rightWasResting; //Field offset: 0xFE
	private float hitSlip; //Field offset: 0x100
	private Vector3 hitNormal; //Field offset: 0x104
	private float leftSlip; //Field offset: 0x110
	private float rightSlip; //Field offset: 0x114
	private Vector3 leftSlipNormal; //Field offset: 0x118
	private Vector3 rightSlipNormal; //Field offset: 0x124
	private float launchedUntil; //Field offset: 0x130
	public HeldShape leftHeld; //Field offset: 0x138
	public HeldShape rightHeld; //Field offset: 0x140
	private Quaternion lastLeftTurn; //Field offset: 0x148
	private Quaternion lastRightTurn; //Field offset: 0x158
	private int leftWhich; //Field offset: 0x168
	private int rightWhich; //Field offset: 0x16C
	private Vector3 hitPoint; //Field offset: 0x170
	private Vector3 leftHeldAt; //Field offset: 0x17C
	private Vector3 rightHeldAt; //Field offset: 0x188
	private Vector3 leftHeldFaces; //Field offset: 0x194
	private Vector3 rightHeldFaces; //Field offset: 0x1A0
	private Collider hitCollider; //Field offset: 0x1B0
	private Collider leftHeldOn; //Field offset: 0x1B8
	private Collider rightHeldOn; //Field offset: 0x1C0
	private bool passing; //Field offset: 0x1C8
	private bool metSoft; //Field offset: 0x1C9
	private Vector3 softPoint; //Field offset: 0x1CC
	private Vector3 softNormal; //Field offset: 0x1D8
	private Collider softCollider; //Field offset: 0x1E8
	private readonly bool[] intoNow; //Field offset: 0x1F0
	private readonly bool[] into; //Field offset: 0x1F8
	private readonly Vector3[] intoAt; //Field offset: 0x200
	private readonly Vector3[] intoFaces; //Field offset: 0x208
	private readonly Collider[] intoOn; //Field offset: 0x210
	private Transform drawnLeft; //Field offset: 0x218
	private Transform drawnRight; //Field offset: 0x220

	public static Player Instance
	{
		 get { } //Length: 88
	}

	private static Player() { }

	public Player() { }

	private void Awake() { }

	public void Carry(Vector3 by) { }

	private bool CollisionsSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 finalPosition, out RaycastHit hitInfo) { }

	private Vector3 CurrentLeftHandPosition() { }

	private Vector3 CurrentRightHandPosition() { }

	public static Transform Drawn(Transform hand) { }

	private void FollowerToHand(Transform follower, Vector3 hand) { }

	private Transform FreeHand(ref Transform drawn, string name, Vector3 at, Quaternion turn) { }

	public static Player get_Instance() { }

	private bool HandCast(int whose, HeldShape held, Vector3 from, Quaternion fromTurn, Vector3 move, Quaternion toTurn, bool singleHand, out Vector3 end, out int which) { }

	public Vector3 HandNow(bool right) { }

	public bool HandOff(bool right) { }

	public bool HeldInto(bool right, out Vector3 at, out Vector3 faces, out Collider on) { }

	public bool HeldTouching(bool right, out Vector3 at, out Vector3 faces, out Collider on) { }

	public void InitializeValues() { }

	public bool IsHandTouching(bool forLeftHand) { }

	private bool IterativeCollisionSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 endPosition, bool singleHand) { }

	public void Launch(Vector3 velocity, float seconds) { }

	private bool Nearest(int n, out RaycastHit hit) { }

	private Vector3 OnYourSide(Vector3 hand) { }

	private Vector3 PositionWithOffset(Transform transformToModify, Vector3 offsetVector) { }

	private void PushOff(Vector3 normal) { }

	private bool Raycast(Vector3 from, Vector3 direction, out RaycastHit hit, float distance, int mask) { }

	public void Slow(float keep) { }

	private bool SphereCast(Vector3 from, float radius, Vector3 direction, out RaycastHit hit, float distance, int mask) { }

	private static Vector3 StillOn(HeldShape held, int which, Vector3 last, Quaternion lastTurn, Vector3 now, Quaternion turn) { }

	private void StoreVelocities() { }

	private Vector3 Touch(Vector3 move, out float slip, out Vector3 normal) { }

	public void Turn(float degrees) { }

	private Vector3 TurnedHand(Vector3 last, Vector3 pivot, Quaternion turn, bool disabled) { }

	private void Update() { }

}

