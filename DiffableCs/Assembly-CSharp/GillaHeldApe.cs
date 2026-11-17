//Type is in global namespace

[DefaultExecutionOrder(85)]
public class GillaHeldApe : MonoBehaviour
{
	private const int Free = null; //Field offset: 0x0
	private const int Held = null; //Field offset: 0x0
	private const int Dropped = null; //Field offset: 0x0
	private const int Down = null; //Field offset: 0x0
	private const float SeamRate = null; //Field offset: 0x0
	private const float LongestSeam = null; //Field offset: 0x0
	private const float EyesOverFloor = null; //Field offset: 0x0
	private const float HeadRadius = null; //Field offset: 0x0
	private const float MostGoing = null; //Field offset: 0x0
	private const float LongestFall = null; //Field offset: 0x0
	private const float DrawnBehindWord = null; //Field offset: 0x0
	private const int Solid = null; //Field offset: 0x0
	private NetworkApe who; //Field offset: 0x20
	private Transform yourHand; //Field offset: 0x28
	private float yourHandTill; //Field offset: 0x30
	private Vector3 yourEyes; //Field offset: 0x34
	private int state; //Field offset: 0x40
	private bool started; //Field offset: 0x44
	private bool falling; //Field offset: 0x45
	private bool landed; //Field offset: 0x46
	private Vector3 seam; //Field offset: 0x48
	private Vector3 drawn; //Field offset: 0x54
	private Vector3 fallAt; //Field offset: 0x60
	private Vector3 fallGoing; //Field offset: 0x6C
	private Vector3 lastNet; //Field offset: 0x78
	private Vector3 going; //Field offset: 0x84
	private float fellFor; //Field offset: 0x90
	private float landedAfter; //Field offset: 0x94
	private float toldFor; //Field offset: 0x98
	private float tiltFollow; //Field offset: 0x9C
	private float yawTook; //Field offset: 0xA0
	private bool tookAgain; //Field offset: 0xA4

	public bool Falling
	{
		 get { } //Length: 8
	}

	public Vector3 Going
	{
		 get { } //Length: 12
	}

	public bool InHand
	{
		 get { } //Length: 16
	}

	public GillaHeldApe() { }

	private void Awake() { }

	private Vector3 Fall(float dt) { }

	public bool get_Falling() { }

	public Vector3 get_Going() { }

	public bool get_InHand() { }

	private void LateUpdate() { }

	public void LetGo(Vector3 eyes, Vector3 velocity) { }

	public void NotFalling() { }

	private bool Slammed(Vector3 at, Vector3 normal) { }

	public void Take(Transform hand, Vector3 eyesFromHand) { }

	public void Take(Transform hand, float seconds = null) { }

}

