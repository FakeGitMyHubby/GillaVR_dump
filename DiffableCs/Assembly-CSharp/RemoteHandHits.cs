//Type is in global namespace

public class RemoteHandHits : MonoBehaviour
{
	private const int Solid = null; //Field offset: 0x0
	public Transform left; //Field offset: 0x20
	public Transform right; //Field offset: 0x28
	[Tooltip("How near a surface a hand counts as on it (m). The locomotion keeps hands 0.05 m off.")]
	public float reach; //Field offset: 0x30
	[Tooltip("Slower than this (m/s) and a hand settling on something makes no sound.")]
	public float minSpeed; //Field offset: 0x34
	[Tooltip("Hand speed (m/s) for a full-volume hit.")]
	public float hardHitSpeed; //Field offset: 0x38
	public float volume; //Field offset: 0x3C
	[Tooltip("Ignore re-touches this soon after the last one (hands sliding along a wall).")]
	public float minInterval; //Field offset: 0x40
	[Tooltip("A touch only counts if the hand was off everything at least this long first (s): a hand resting on the floor jitters in and out of reach.")]
	public float minAirTime; //Field offset: 0x44
	private AudioSource[] sources; //Field offset: 0x48
	private int next; //Field offset: 0x50
	private bool wasL; //Field offset: 0x54
	private bool wasR; //Field offset: 0x55
	private bool started; //Field offset: 0x56
	private Vector3 lastL; //Field offset: 0x58
	private Vector3 lastR; //Field offset: 0x64
	private float coolL; //Field offset: 0x70
	private float coolR; //Field offset: 0x74
	private float offL; //Field offset: 0x78
	private float offR; //Field offset: 0x7C
	private float speedL; //Field offset: 0x80
	private float speedR; //Field offset: 0x84

	public RemoteHandHits() { }

	private void Hand(Vector3 pos, ref bool was, ref Vector3 last, ref float cool, ref float off, ref float lastSpeed, float dt) { }

	private void LateUpdate() { }

	private void Start() { }

}

