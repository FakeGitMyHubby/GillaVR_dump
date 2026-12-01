//Type is in global namespace

public class MicLevel : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<RaycastHit> <>9__140_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Unblocked>b__140_0(RaycastHit x, RaycastHit y) { }

	}

	public static bool TestDenied; //Field offset: 0x0
	private static int <Asks>k__BackingField; //Field offset: 0x4
	private static bool asked; //Field offset: 0x8
	public float minDb; //Field offset: 0x20
	public float maxDb; //Field offset: 0x24
	public float attack; //Field offset: 0x28
	public float release; //Field offset: 0x2C
	public int sampleWindow; //Field offset: 0x30
	public bool useKeyboardFallback; //Field offset: 0x34
	public KeyCode testKey; //Field offset: 0x38
	private float <Level>k__BackingField; //Field offset: 0x3C
	private float <RawLevel>k__BackingField; //Field offset: 0x40
	private float <Db>k__BackingField; //Field offset: 0x44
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
		 get { } //Length: 72
		private set { } //Length: 76
	}

	public float Db
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float Level
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float RawLevel
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MicState State
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private Key TestKeyMapped
	{
		 get { } //Length: 208
	}

	public MicLevel() { }

	public static void AskOnce() { }

	private void Awake() { }

	private static void Forget() { }

	public static bool get_Allowed() { }

	public static int get_Asks() { }

	public float get_Db() { }

	public float get_Level() { }

	public float get_RawLevel() { }

	public MicState get_State() { }

	private Key get_TestKeyMapped() { }

	private void OnApplicationFocus(bool focused) { }

	private void OnDisable() { }

	public void Restart() { }

	private static void set_Asks(int value) { }

	private void set_Db(float value) { }

	private void set_Level(float value) { }

	private void set_RawLevel(float value) { }

	private void set_State(MicState value) { }

	private void Start() { }

	private void StopMic() { }

	private void TryStartMic() { }

	private void Update() { }

}

