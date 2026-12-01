//Type is in global namespace

public class MonsterStoop : MonoBehaviour
{
	public Transform root; //Field offset: 0x20
	public Transform neck; //Field offset: 0x28
	public Transform head; //Field offset: 0x30
	public Transform upL; //Field offset: 0x38
	public Transform loL; //Field offset: 0x40
	public Transform endL; //Field offset: 0x48
	public Transform upR; //Field offset: 0x50
	public Transform loR; //Field offset: 0x58
	public Transform endR; //Field offset: 0x60
	public float topOverHead; //Field offset: 0x68
	public float clearance; //Field offset: 0x6C
	public float lookAhead; //Field offset: 0x70
	public float mostDown; //Field offset: 0x74
	public float mostLean; //Field offset: 0x78
	private float <Down>k__BackingField; //Field offset: 0x7C
	private float ceiling; //Field offset: 0x80
	private float nextLook; //Field offset: 0x84
	private Animator anim; //Field offset: 0x88

	public float Down
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MonsterStoop() { }

	private void Awake() { }

	public float get_Down() { }

	private void LateUpdate() { }

	private void Leg(Transform up, Transform lo, Transform end, Vector3 hock, Quaternion turn, Vector3 side) { }

	private void Look() { }

	private void set_Down(float value) { }

}

