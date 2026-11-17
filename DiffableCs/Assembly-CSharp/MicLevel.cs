//Type is in global namespace

public class MicLevel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__132_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Unblocked>b__132_0(RaycastHit x, RaycastHit y) { }

	}

	public static bool TestDenied; //Field offset: 0x0
	[CompilerGenerated]
	private static int <Asks>k__BackingField; //Field offset: 0x4
	private static bool asked; //Field offset: 0x8
	[Header("Range (dBFS)")]
	[Tooltip("Below this you count as silent. The Quest mic runs quiet, hence the low floor.")]
	public float minDb; //Field offset: 0x20
	[Tooltip("At this and above the face is at full stretch (shouting).")]
	public float maxDb; //Field offset: 0x24
	[Header("Response")]
	[Tooltip("How fast the face opens when you start talking.")]
	public float attack; //Field offset: 0x28
	[Tooltip("How fast it settles back when you stop.")]
	public float release; //Field offset: 0x2C
	public int sampleWindow; //Field offset: 0x30
	[Header("Testing without a mic")]
	public bool useKeyboardFallback; //Field offset: 0x34
	public KeyCode testKey; //Field offset: 0x38
	[CompilerGenerated]
	private float <Level>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private float <RawLevel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private float <Db>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private MicState <State>k__BackingField; //Field offset: 0x48
	public float ExternalLevel; //Field offset: 0x4C
	public bool externalOnly; //Field offset: 0x50
	private AudioClip clip; //Field offset: 0x58
	private string device; //Field offset: 0x60
	private float[] buffer; //Field offset: 0x68
	private int lastPos; //Field offset: 0x70
	private float posStuckFor; //Field offset: 0x74
	private float retryIn; //Field offset: 0x78
	private int rateIndex; //Field offset: 0x7C
	private float zeroFor; //Field offset: 0x80
	private KeyCode mappedFrom; //Field offset: 0x84
	private Key mappedKey; //Field offset: 0x88

	public static bool Allowed
	{
		 get { } //Length: 68
	}

	public static int Asks
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 76
	}

	public float Db
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float RawLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MicState State
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private Key TestKeyMapped
	{
		 get { } //Length: 208
	}

	public MicLevel() { }

	public static void AskOnce() { }

	private void Awake() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static bool get_Allowed() { }

	[CompilerGenerated]
	public static int get_Asks() { }

	[CompilerGenerated]
	public float get_Db() { }

	[CompilerGenerated]
	public float get_Level() { }

	[CompilerGenerated]
	public float get_RawLevel() { }

	[CompilerGenerated]
	public MicState get_State() { }

	private Key get_TestKeyMapped() { }

	private void OnApplicationFocus(bool focused) { }

	private void OnDisable() { }

	public void Restart() { }

	[CompilerGenerated]
	private static void set_Asks(int value) { }

	[CompilerGenerated]
	private void set_Db(float value) { }

	[CompilerGenerated]
	private void set_Level(float value) { }

	[CompilerGenerated]
	private void set_RawLevel(float value) { }

	[CompilerGenerated]
	private void set_State(MicState value) { }

	private void Start() { }

	private void StopMic() { }

	private void TryStartMic() { }

	private void Update() { }

}

