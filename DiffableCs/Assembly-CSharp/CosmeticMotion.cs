//Type is in global namespace

[DefaultExecutionOrder(200)]
public class CosmeticMotion : MonoBehaviour
{
	public class Limb
	{
		public Transform bone; //Field offset: 0x10
		[Tooltip("The limb's far end: what the spring moves.")]
		public Transform tip; //Field offset: 0x18
		[Tooltip("How hard it's pulled back to its rest, and how quickly it settles (low: wobbles for longer).")]
		public float stiffness; //Field offset: 0x20
		[Tooltip("How hard it's pulled back to its rest, and how quickly it settles (low: wobbles for longer).")]
		public float damping; //Field offset: 0x24
		[Tooltip("How far gravity drags its far end, in lengths of the limb.")]
		public float sag; //Field offset: 0x28
		[Tooltip("The furthest it turns from its rest, degrees.")]
		public float maxAngle; //Field offset: 0x2C
		public Quaternion rest; //Field offset: 0x30
		public Vector3 at; //Field offset: 0x40
		public Vector3 vel; //Field offset: 0x4C
		public Vector3 lastTip; //Field offset: 0x58

		public Limb() { }

	}

	[Tooltip("Degrees a propeller turns per metre the cosmetic travels.")]
	public float spinPerMetre; //Field offset: 0x20
	[Tooltip("The fastest it turns, degrees a second.")]
	public float maxSpin; //Field offset: 0x24
	[Tooltip("How it turns standing still, degrees a second (the shop's stands give theirs some).")]
	public float idleSpin; //Field offset: 0x28
	[Tooltip("How quickly it winds down once you stop (per second).")]
	public float spinDown; //Field offset: 0x2C
	[Tooltip("The swinging parts' spring: how stiff, and how quickly it settles.")]
	public float swayStiffness; //Field offset: 0x30
	[Tooltip("The swinging parts' spring: how stiff, and how quickly it settles.")]
	public float swayDamping; //Field offset: 0x34
	[Tooltip("Degrees a swinging part is flung per m/s² the head speeds up, slows down or turns; and the most it swings.")]
	public float swayPerAccel; //Field offset: 0x38
	[Tooltip("Degrees a swinging part is flung per m/s² the head speeds up, slows down or turns; and the most it swings.")]
	public float maxSway; //Field offset: 0x3C
	private readonly List<Part> spins; //Field offset: 0x40
	private readonly List<Part> sways; //Field offset: 0x48
	private Vector3 lastPos; //Field offset: 0x50
	private float spinAngle; //Field offset: 0x5C
	private float spinSpeed; //Field offset: 0x60
	private bool started; //Field offset: 0x64

	public CosmeticMotion() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	private static Vector3 Tip(Part p) { }

}

