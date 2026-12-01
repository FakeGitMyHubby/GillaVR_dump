//Type is in global namespace

public class GillaSplashGate : MonoBehaviour
{
	public Transform[] doors; //Field offset: 0x20
	public Collider block; //Field offset: 0x28
	public float rise; //Field offset: 0x30
	public float seconds; //Field offset: 0x34
	public AudioClip[] moveSounds; //Field offset: 0x38
	private Vector3[] rest; //Field offset: 0x40
	private float open; //Field offset: 0x48
	private bool want; //Field offset: 0x4C

	public bool Open
	{
		 get { } //Length: 20
	}

	public GillaSplashGate() { }

	private void Awake() { }

	public bool get_Open() { }

	public void Set(bool up) { }

	private void Update() { }

}

