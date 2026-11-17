//Type is in global namespace

public class BlackHoleField : MonoBehaviour
{
	private const float Grow = null; //Field offset: 0x0
	private const float Pull = null; //Field offset: 0x0
	private const float Shut = null; //Field offset: 0x0
	private const float Radius = null; //Field offset: 0x0
	private float t; //Field offset: 0x20
	private bool mine; //Field offset: 0x24
	private bool burst; //Field offset: 0x25
	private PocketBlackHole look; //Field offset: 0x28
	private Transform horizon; //Field offset: 0x30
	private Transform disc; //Field offset: 0x38
	private ParticleSystem swirl; //Field offset: 0x40
	private Light glow; //Field offset: 0x48
	private AudioSource hum; //Field offset: 0x50
	private float glowMax; //Field offset: 0x58
	private readonly List<Rigidbody> caught; //Field offset: 0x60
	private readonly HashSet<Rigidbody> gravityOff; //Field offset: 0x68

	public BlackHoleField() { }

	public void Begin(PocketBlackHole p, bool yours) { }

	private void Burst() { }

	private void FixedUpdate() { }

	private void OnDestroy() { }

	private void Update() { }

}

