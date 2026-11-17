//Type is in global namespace

public class MonsterAnimEvents : MonoBehaviour
{
	public const float ScreamVolume = null; //Field offset: 0x0
	private static AnimationCurve farFall; //Field offset: 0x0
	internal const int Walls = null; //Field offset: 0x0
	private static AnimationCurve farWet; //Field offset: 0x8
	private static AudioListener ears; //Field offset: 0x10
	public MonsterBrain brain; //Field offset: 0x20
	public AudioClip[] footsteps; //Field offset: 0x28
	[Range(0, 1)]
	public float footstepVolume; //Field offset: 0x30
	[Tooltip("Bigger monsters stomp lower: 1 = as recorded.")]
	public float footstepPitch; //Field offset: 0x34
	[Tooltip("Each step's pitch is picked between these (times Footstep Pitch), never near the last step's, so every step sounds a little different, as your own hands' do (HandFeedback: 0.88 to 1.12).")]
	public float stepPitchLow; //Field offset: 0x38
	[Tooltip("Each step's pitch is picked between these (times Footstep Pitch), never near the last step's, so every step sounds a little different, as your own hands' do (HandFeedback: 0.88 to 1.12).")]
	public float stepPitchHigh; //Field offset: 0x3C
	[Tooltip("How far its footsteps carry (m): full within a couple of metres, about a third by 8 m, a faint thud out near here - and the further off, the more of what reaches you is the building's echo.")]
	public float footstepRange; //Field offset: 0x40
	public AudioClip[] grabSounds; //Field offset: 0x48
	[Tooltip("Its jumpscare: screamed in your face the moment it grabs you (KillGrab), loud (Skull3: the user's screams.mp3).")]
	public AudioClip[] jumpscareSounds; //Field offset: 0x50
	public float jumpscareVolume; //Field offset: 0x58
	[Tooltip("Its kill has its own cue for the scream (KillScream), later than the grab: Skull3 screams as he holds you up to his face, through the stab and the bite.")]
	public bool screamOnCue; //Field offset: 0x5C
	public AudioClip[] biteSounds; //Field offset: 0x60
	[Tooltip("Claws through your chest (KillStab).")]
	public AudioClip[] stabSounds; //Field offset: 0x68
	[Tooltip("You hitting the floor: thrown, or knocked over (KillLand).")]
	public AudioClip[] landSounds; //Field offset: 0x70
	[Tooltip("Its claws digging in at a hazard door's foot (the Pry clip's PryScrape).")]
	public AudioClip[] clawSounds; //Field offset: 0x78
	[Tooltip("Its palms slamming a shut hazard door before it pries it (the Pry clip's PryBang).")]
	public AudioClip[] bangSounds; //Field offset: 0x80
	[Tooltip("Your arm torn off in its kill (KillTear: Gullet grinds your right arm off before it eats you).")]
	public AudioClip[] tearSounds; //Field offset: 0x88
	public bool stepsByHand; //Field offset: 0x90
	private float lastStep; //Field offset: 0x94
	private float lastStepPitch; //Field offset: 0x98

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

	private void Step(Vector3 at, float volume) { }

	public void Stomp(Vector3 at, float hard) { }

}

