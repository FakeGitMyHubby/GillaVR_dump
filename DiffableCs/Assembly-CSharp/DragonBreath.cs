//Type is in global namespace

public class DragonBreath : MonoBehaviour
{
	public ParticleSystem flames; //Field offset: 0x20
	public ParticleSystem embers; //Field offset: 0x28
	public ParticleSystem smoke; //Field offset: 0x30
	[Tooltip("Lights up the walls while you breathe.")]
	public Light glow; //Field offset: 0x38
	[Tooltip("The fire's roar, looped (its volume follows the fire).")]
	public AudioSource roar; //Field offset: 0x40
	[Range(0, 1)]
	[Tooltip("How far into a scream (0-1) the fire starts.")]
	public float from; //Field offset: 0x48
	public float flameRate; //Field offset: 0x4C
	public float emberRate; //Field offset: 0x50
	public float smokeRate; //Field offset: 0x54
	public float glowIntensity; //Field offset: 0x58
	public float roarVolume; //Field offset: 0x5C
	[Range(0, 1)]
	[Tooltip("Talking's fire: how much of the scream's (0-1) a word puffs out, at its loudest.")]
	public float talkFire; //Field offset: 0x60
	private ApeFace face; //Field offset: 0x68
	private float fire; //Field offset: 0x70
	private bool mirror; //Field offset: 0x74
	private bool firstPerson; //Field offset: 0x75

	public DragonBreath() { }

	private static void Rate(ParticleSystem ps, float rate) { }

	private void Set(float k) { }

	private void Start() { }

	private void Update() { }

	private static float Yours(out float talk) { }

}

