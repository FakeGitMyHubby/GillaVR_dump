//Type is in global namespace

public class RemoteHandHits : MonoBehaviour
{
	public Transform left; //Field offset: 0x20
	public Transform right; //Field offset: 0x28
	public Func<bool, bool> gone; //Field offset: 0x30
	public float reach; //Field offset: 0x38
	public float minSpeed; //Field offset: 0x3C
	public float hardHitSpeed; //Field offset: 0x40
	public float volume; //Field offset: 0x44
	public float minInterval; //Field offset: 0x48
	public float minAirTime; //Field offset: 0x4C
	private AudioSource[] sources; //Field offset: 0x50
	private int next; //Field offset: 0x58
	private bool wasL; //Field offset: 0x5C
	private bool wasR; //Field offset: 0x5D
	private bool started; //Field offset: 0x5E
	private Vector3 lastL; //Field offset: 0x60
	private Vector3 lastR; //Field offset: 0x6C
	private float coolL; //Field offset: 0x78
	private float coolR; //Field offset: 0x7C
	private float offL; //Field offset: 0x80
	private float offR; //Field offset: 0x84
	private float speedL; //Field offset: 0x88
	private float speedR; //Field offset: 0x8C

	public RemoteHandHits() { }

	private void Hand(Vector3 pos, ref bool was, ref Vector3 last, ref float cool, ref float off, ref float lastSpeed, float dt) { }

	private void LateUpdate() { }

	private void Start() { }

}

