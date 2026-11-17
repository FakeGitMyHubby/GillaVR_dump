//Type is in global namespace

public class TryOnTube : MonoBehaviour
{
	private static readonly int BaseColor; //Field offset: 0x0
	private const float MonsterWidest = null; //Field offset: 0x0
	private const float MonsterTaller = null; //Field offset: 0x0
	[Tooltip("What spins: the little ape stands on it.")]
	public Transform turntable; //Field offset: 0x20
	[Tooltip("The little ape (a copy of the avatar): it wears what's being tried on.")]
	public CosmeticWearer ape; //Field offset: 0x28
	public ApeColor apeColour; //Field offset: 0x30
	[Tooltip("The yellow ring at the tube's foot, turned with a fingertip (about this object's up).")]
	public Transform ring; //Field offset: 0x38
	public float ringRadius; //Field offset: 0x40
	public Transform[] fingertips; //Field offset: 0x48
	[Tooltip("How fast it turns by itself (degrees a second).")]
	public float idleSpin; //Field offset: 0x50
	[Tooltip("A glow that rises up the tube when something's bought (Flash).")]
	public Renderer glow; //Field offset: 0x58
	[Tooltip("The little ape floats (user 11-04: \"make him like float, like have a little float animation\"): how high over the turntable (m), how far up and down it bobs (m), one bob every this many seconds, how far it rocks (degrees).")]
	public float hover; //Field offset: 0x60
	[Tooltip("The little ape floats (user 11-04: \"make him like float, like have a little float animation\"): how high over the turntable (m), how far up and down it bobs (m), one bob every this many seconds, how far it rocks (degrees).")]
	public float bob; //Field offset: 0x64
	[Tooltip("The little ape floats (user 11-04: \"make him like float, like have a little float animation\"): how high over the turntable (m), how far up and down it bobs (m), one bob every this many seconds, how far it rocks (degrees).")]
	public float bobTime; //Field offset: 0x68
	[Tooltip("The little ape floats (user 11-04: \"make him like float, like have a little float animation\"): how high over the turntable (m), how far up and down it bobs (m), one bob every this many seconds, how far it rocks (degrees).")]
	public float rock; //Field offset: 0x6C
	private int finger; //Field offset: 0x70
	private float lastAngle; //Field offset: 0x74
	private float spin; //Field offset: 0x78
	private float flash; //Field offset: 0x7C
	private Vector3 apeRest; //Field offset: 0x80
	private Vector3 monsterRest; //Field offset: 0x8C
	private Quaternion apeRestTurn; //Field offset: 0x98
	private Quaternion monsterRestTurn; //Field offset: 0xA8
	private bool rested; //Field offset: 0xB8
	private MonsterDisplay monster; //Field offset: 0xC0
	private Entry monsterShown; //Field offset: 0xC8
	private MaterialPropertyBlock block; //Field offset: 0xD0

	public string Showing
	{
		 get { } //Length: 144
	}

	private static TryOnTube() { }

	public TryOnTube() { }

	private float Angle(Vector3 world) { }

	public void Flash() { }

	private void Float() { }

	public string get_Showing() { }

	private void Glow(float dt) { }

	private void InYourColour() { }

	private void Rest() { }

	private static Bounds Round(GameObject go) { }

	public void ShowMonster(Entry e) { }

	private void Start() { }

	private int Touching(float slack) { }

	public void TryOn(byte[] bySlot) { }

	private void Turn(float degrees) { }

	private void Update() { }

}

