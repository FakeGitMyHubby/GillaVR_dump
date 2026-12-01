//Type is in global namespace

public class RobotSaw : MonoBehaviour
{
	private struct <>c__DisplayClass63_0
	{
		public Transform at; //Field offset: 0x0
		public RobotSaw <>4__this; //Field offset: 0x8
		public int made; //Field offset: 0x10

	}

	private sealed class <Prepare>d__87 : Func<Substring, string>, T, Func<SwitchCase, bool>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MonsterWounds <>4__this; //Field offset: 0x20
		public MonsterGore baked; //Field offset: 0x28
		private <>c__DisplayClass87_0 <>8__1; //Field offset: 0x30
		private Mesh <imported>5__2; //Field offset: 0x38
		private Mesh <m>5__3; //Field offset: 0x40
		private Vector3[] <faces>5__4; //Field offset: 0x48
		private BoneWeight[] <weights>5__5; //Field offset: 0x50
		private Material[] <mats>5__6; //Field offset: 0x58
		private Task <sums>5__7; //Field offset: 0x60
		private int <s>5__8; //Field offset: 0x68
		private Piece[] <>7__wrap8; //Field offset: 0x70

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Prepare>d__87(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public enum Phase : int
	{
		Rest = null,
		Deploy = null,
		Spin = null,
		Retract = null,
	}

	private static AnimationCurve fall; //Field offset: 0x0
	private static AnimationCurve wet; //Field offset: 0x8
	private static AudioListener ears; //Field offset: 0x10
	public static readonly string[] States; //Field offset: 0x18
	public static float TestTrigger; //Field offset: 0x20
	private static readonly int TimeId; //Field offset: 0x24
	private static readonly int[] StateIds; //Field offset: 0x28
	public AudioClip deploySound; //Field offset: 0x20
	public AudioClip retractSound; //Field offset: 0x28
	public AudioClip motorRun; //Field offset: 0x30
	public AudioClip motorCut; //Field offset: 0x38
	public float motorAt; //Field offset: 0x40
	public float spinUp; //Field offset: 0x44
	public float brakeSeconds; //Field offset: 0x48
	public float brakePitch; //Field offset: 0x4C
	public float mechVolume; //Field offset: 0x50
	public float motorVolume; //Field offset: 0x54
	public float range; //Field offset: 0x58
	public float demoVolume; //Field offset: 0x5C
	public float demoRange; //Field offset: 0x60
	private AudioSource[] mech; //Field offset: 0x68
	private AudioSource run; //Field offset: 0x70
	private AudioSource cut; //Field offset: 0x78
	private AudioLowPassFilter[] lows; //Field offset: 0x80
	private readonly float[] mechGain; //Field offset: 0x88
	private readonly float[] mechWant; //Field offset: 0x90
	private int mechNow; //Field offset: 0x98
	private int way; //Field offset: 0x9C
	private float motorGain; //Field offset: 0xA0
	private float brakeFrom; //Field offset: 0xA4
	private float cutMix; //Field offset: 0xA8
	private float bitUntil; //Field offset: 0xAC
	private float nextHear; //Field offset: 0xB0
	private float heard; //Field offset: 0xB4
	private float heardTo; //Field offset: 0xB8
	private float muffle; //Field offset: 0xBC
	private float muffleTo; //Field offset: 0xC0
	private bool motorOn; //Field offset: 0xC4
	private bool braking; //Field offset: 0xC5
	private bool voicesForDemo; //Field offset: 0xC6
	private AudioClip mechLater; //Field offset: 0xC8
	private float mechLaterFrom; //Field offset: 0xD0
	private float mechLaterAt; //Field offset: 0xD4
	private GillaSawHits hits; //Field offset: 0xD8
	public Animator animator; //Field offset: 0xE0
	public float deploySeconds; //Field offset: 0xE8
	public float spinSeconds; //Field offset: 0xEC
	public float retractSeconds; //Field offset: 0xF0
	public float foldBackSpeed; //Field offset: 0xF4
	public float foldStarts; //Field offset: 0xF8
	public float foldSeconds; //Field offset: 0xFC
	public float foldFrom; //Field offset: 0x100
	public float deployFrames; //Field offset: 0x104
	public float takeOverAt; //Field offset: 0x108
	public bool demo; //Field offset: 0x10C
	public bool keepOut; //Field offset: 0x10D
	public float fingerCurl; //Field offset: 0x110
	public float thumbCurl; //Field offset: 0x114
	public float tipMore; //Field offset: 0x118
	private Phase phase; //Field offset: 0x11C
	private float t; //Field offset: 0x120
	private bool held; //Field offset: 0x124
	private int layer; //Field offset: 0x128
	private int playing; //Field offset: 0x12C
	private HandPoser hand; //Field offset: 0x130
	private Transform[] curled; //Field offset: 0x138
	private Vector3[] hinge; //Field offset: 0x140
	private Quaternion[] animated; //Field offset: 0x148
	private Quaternion[] wrote; //Field offset: 0x150
	private float grip; //Field offset: 0x158
	private float gripVel; //Field offset: 0x15C
	private float thumb; //Field offset: 0x160
	private float thumbVel; //Field offset: 0x164
	private float atRest; //Field offset: 0x168
	private bool curlReady; //Field offset: 0x16C
	private int startFrame; //Field offset: 0x170

	public bool Braking
	{
		 get { } //Length: 144
	}

	public float CutShare
	{
		 get { } //Length: 8
	}

	public float FingersCurled
	{
		 get { } //Length: 16
	}

	public float Into
	{
		 get { } //Length: 8
	}

	public AudioClip MechPlaying
	{
		 get { } //Length: 160
	}

	public float MechTime
	{
		 get { } //Length: 72
	}

	public bool MotorHeard
	{
		 get { } //Length: 168
	}

	public float MotorLevel
	{
		 get { } //Length: 8
	}

	public bool MotorRunning
	{
		 get { } //Length: 144
	}

	public Phase Now
	{
		 get { } //Length: 8
	}

	private static RobotSaw() { }

	public RobotSaw() { }

	private Transform <BuildCurl>g__Bone|122_0(string n) { }

	internal static Vector3 <BuildCurl>g__Past|122_1(Transform a, Transform b) { }

	internal static bool <Hear>g__Blocked|65_0(Vector3 a, Vector3 b, ref <>c__DisplayClass65_0 unnamed_param_2) { }

	private AudioSource <MakeVoices>g__Voice|63_0(string name, bool loop, int priority, ref <>c__DisplayClass63_0 unnamed_param_3) { }

	public void Bit() { }

	private void BuildCurl() { }

	private float FoldFrame(float s) { }

	private void FoldingBack(float from) { }

	public bool get_Braking() { }

	public float get_CutShare() { }

	public float get_FingersCurled() { }

	public float get_Into() { }

	public AudioClip get_MechPlaying() { }

	public float get_MechTime() { }

	public bool get_MotorHeard() { }

	public float get_MotorLevel() { }

	public bool get_MotorRunning() { }

	public Phase get_Now() { }

	private void Go(Phase p, float at) { }

	private void Hear() { }

	private void Hush() { }

	private void LateUpdate() { }

	private void MakeVoices() { }

	private void Mech(AudioClip clip, float from, float delay) { }

	private void MotorOff() { }

	private void MotorOn() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reach() { }

	private static void ResetStatics() { }

	private void Show() { }

	private void Sounds(Phase was, float dt) { }

	private static void Spring(ref float v, ref float vel, float target, float dt) { }

	private void Start() { }

	private float Trigger() { }

	private void Update() { }

}

