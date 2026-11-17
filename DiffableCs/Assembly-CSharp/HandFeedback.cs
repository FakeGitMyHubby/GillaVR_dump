//Type is in global namespace

[DefaultExecutionOrder(50)]
[RequireComponent(typeof(Player))]
public class HandFeedback : MonoBehaviour
{
	public AudioClip footstep; //Field offset: 0x20
	[Range(0, 1)]
	public float volume; //Field offset: 0x28
	[Tooltip("Random pitch range around 1, so the same sound never repeats exactly.")]
	public float pitchMin; //Field offset: 0x2C
	[Tooltip("Random pitch range around 1, so the same sound never repeats exactly.")]
	public float pitchMax; //Field offset: 0x30
	[Tooltip("Hand speed (m/s) for a full-volume, full-strength hit.")]
	public float hardHitSpeed; //Field offset: 0x34
	[Tooltip("Ignore re-touches this soon after the last one (hands sliding along a wall).")]
	public float minInterval; //Field offset: 0x38
	[Tooltip("A touch only counts if the hand was off everything at least this long first (s).")]
	public float minAirTime; //Field offset: 0x3C
	[Tooltip("...and was moving at least this fast (m/s) as it came down.")]
	public float minSpeed; //Field offset: 0x40
	[Header("Vibration")]
	[Range(0, 1)]
	public float hapticMin; //Field offset: 0x44
	[Range(0, 1)]
	public float hapticMax; //Field offset: 0x48
	public float hapticSeconds; //Field offset: 0x4C
	private Player gt; //Field offset: 0x50
	private AudioSource[] sources; //Field offset: 0x58
	private int next; //Field offset: 0x60
	private bool wasL; //Field offset: 0x64
	private bool wasR; //Field offset: 0x65
	private Vector3 lastL; //Field offset: 0x68
	private Vector3 lastR; //Field offset: 0x74
	private float coolL; //Field offset: 0x80
	private float coolR; //Field offset: 0x84
	private float offL; //Field offset: 0x88
	private float offR; //Field offset: 0x8C
	private float speedL; //Field offset: 0x90
	private float speedR; //Field offset: 0x94

	public HandFeedback() { }

	private void LateUpdate() { }

	private void Play(Vector3 at, Collider surface, float loud) { }

	private void Start() { }

	private void Step(Transform hand, bool touching, ref bool was, ref Vector3 last, ref float cool, ref float off, ref float lastSpeed, XRNode node, float dt) { }

}

