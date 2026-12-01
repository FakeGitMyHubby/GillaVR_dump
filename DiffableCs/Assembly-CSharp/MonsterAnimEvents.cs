//Type is in global namespace

public class MonsterAnimEvents : MonoBehaviour
{
	private static AnimationCurve farFall; //Field offset: 0x0
	private static AnimationCurve farWet; //Field offset: 0x8
	private static AudioListener ears; //Field offset: 0x10
	public MonsterBrain brain; //Field offset: 0x20
	public AudioClip[] footsteps; //Field offset: 0x28
	public AudioClip[] hammerSteps; //Field offset: 0x30
	public float footstepVolume; //Field offset: 0x38
	public float footstepPitch; //Field offset: 0x3C
	public float stepPitchLow; //Field offset: 0x40
	public float stepPitchHigh; //Field offset: 0x44
	public float footstepRange; //Field offset: 0x48
	public AudioClip[] grabSounds; //Field offset: 0x50
	public AudioClip[] jumpscareSounds; //Field offset: 0x58
	public float jumpscareVolume; //Field offset: 0x60
	public bool screamOnCue; //Field offset: 0x64
	public AudioClip[] biteSounds; //Field offset: 0x68
	public AudioClip[] stabSounds; //Field offset: 0x70
	public AudioClip[] landSounds; //Field offset: 0x78
	public AudioClip[] clawSounds; //Field offset: 0x80
	public AudioClip[] bangSounds; //Field offset: 0x88
	public AudioClip[] tearSounds; //Field offset: 0x90
	public bool stepsByHand; //Field offset: 0x98
	private float lastStep; //Field offset: 0x9C
	private float lastStepPitch; //Field offset: 0xA0

	private bool KillingYou
	{
		 get { } //Length: 264
	}

	public MonsterAnimEvents() { }

	private void Buzz(XRNode node, float amp, float seconds) { }

	public void Footstep(AnimationEvent e) { }

	private bool get_KillingYou() { }

	public void KillBite() { }

	public void KillBlink() { }

	public void KillGrab() { }

	public void KillGrind() { }

	public void KillLand() { }

	public void KillNip() { }

	public void KillScream() { }

	public void KillStab() { }

	public void KillTear() { }

	public void KillThrow() { }

	public void KillTwist() { }

	private bool Muffled(Vector3 at) { }

	private AudioSource Play(AudioClip[] clips, float volume, float pitch, float range) { }

	public void PryBang() { }

	public void PryScrape() { }

	private void Step(Vector3 at, float volume, AudioClip[] clips = null) { }

	public void Stomp(Vector3 at, float hard, bool rightHand = null) { }

}

