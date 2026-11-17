//Type is in global namespace

[DefaultExecutionOrder(70)]
public class MonsterStoop : MonoBehaviour
{
	private const float Speed = null; //Field offset: 0x0
	private const int Solid = null; //Field offset: 0x0
	private const float LookEvery = null; //Field offset: 0x0
	public Transform root; //Field offset: 0x20
	public Transform neck; //Field offset: 0x28
	public Transform head; //Field offset: 0x30
	public Transform upL; //Field offset: 0x38
	public Transform loL; //Field offset: 0x40
	public Transform endL; //Field offset: 0x48
	public Transform upR; //Field offset: 0x50
	public Transform loR; //Field offset: 0x58
	public Transform endR; //Field offset: 0x60
	[Tooltip("How far the top of its skull is over its head bone, m.")]
	public float topOverHead; //Field offset: 0x68
	[Tooltip("How far under a ceiling it keeps the top of its skull, m.")]
	public float clearance; //Field offset: 0x6C
	[Tooltip("How far ahead it looks for one, m.")]
	public float lookAhead; //Field offset: 0x70
	[Tooltip("The most it comes down, m.")]
	public float mostDown; //Field offset: 0x74
	[Tooltip("How far it leans forward when it's right down, degrees.")]
	public float mostLean; //Field offset: 0x78
	[CompilerGenerated]
	private float <Down>k__BackingField; //Field offset: 0x7C
	private float ceiling; //Field offset: 0x80
	private float nextLook; //Field offset: 0x84
	private Animator anim; //Field offset: 0x88

	public float Down
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MonsterStoop() { }

	private void Awake() { }

	[CompilerGenerated]
	public float get_Down() { }

	private void LateUpdate() { }

	private void Leg(Transform up, Transform lo, Transform end, Vector3 hock, Quaternion turn, Vector3 side) { }

	private void Look() { }

	[CompilerGenerated]
	private void set_Down(float value) { }

}

