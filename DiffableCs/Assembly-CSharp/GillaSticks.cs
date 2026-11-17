//Type is in global namespace

public static class GillaSticks
{
	private static readonly List<InputDevice> devices; //Field offset: 0x0
	public const float Resqueeze = null; //Field offset: 0x0
	public const float GripSettle = null; //Field offset: 0x0
	public const float SmallQuick = null; //Field offset: 0x0
	public const float SmallNear = null; //Field offset: 0x0
	public const float PushSmall = null; //Field offset: 0x0
	private const float AfterHold = null; //Field offset: 0x0
	private const float NoThumb = null; //Field offset: 0x0
	private const float Creep = null; //Field offset: 0x0
	public const float BackNear = null; //Field offset: 0x0
	public const float NearBase = null; //Field offset: 0x0
	public const float PushQuick = null; //Field offset: 0x0
	public const float PushLeast = null; //Field offset: 0x0
	public const float HoldOff = null; //Field offset: 0x0
	public const float HoldOn = null; //Field offset: 0x0
	private const float GripOff = null; //Field offset: 0x0
	public const float PushFar = null; //Field offset: 0x0
	public const float PushTime = null; //Field offset: 0x0
	public const float TouchGrace = null; //Field offset: 0x0
	private const float RestSettle = null; //Field offset: 0x0
	public const float PushedAt = null; //Field offset: 0x0
	private const float RestMostGripped = null; //Field offset: 0x0
	private const float RestMost = null; //Field offset: 0x0
	private const float GripOn = null; //Field offset: 0x0
	public const float MiddleUnder = null; //Field offset: 0x0
	private static readonly bool[] doubted; //Field offset: 0x8
	private static readonly float[] middleAt; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"stick", "feels", "touched", "grip"})]
	public static Func<int, ValueTuple<Vector2, bool, bool, float>> TestRaw; //Field offset: 0x18
	private static readonly bool[] touchWorks; //Field offset: 0x20
	private static readonly float[] touchedAt; //Field offset: 0x28
	private static readonly float[] toldAt; //Field offset: 0x30
	private static readonly Vector2[] rest; //Field offset: 0x38
	private static readonly float[] restAt; //Field offset: 0x40
	private static readonly bool[] gripped; //Field offset: 0x48
	private static readonly bool[] holding; //Field offset: 0x50
	private static readonly bool[] pushing; //Field offset: 0x58
	private static readonly Vector2[] holdBase; //Field offset: 0x60
	private static readonly float[] nearAt; //Field offset: 0x68
	private static readonly float[] squeezedAt; //Field offset: 0x70
	private static readonly float[] letGoAt; //Field offset: 0x78
	private static readonly float[] settledFrom; //Field offset: 0x80
	private static readonly float[] smallNearAt; //Field offset: 0x88
	private static readonly float[] gripLow; //Field offset: 0x90
	private static readonly float[] pushEnd; //Field offset: 0x98

	private static GillaSticks() { }

	public static bool Believed(int hand) { }

	public static Vector2 Dead(Vector2 stick, float deadzone) { }

	private static void Doubt(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static void ForgetTouch() { }

	public static Vector2 Gate(int hand, Vector2 stick, bool feels, bool touched, float now, bool gripped = null, bool trustPushes = null) { }

	private static bool Hold(int hand, Vector2 stick, bool feels, bool touched, float grip, float now) { }

	public static ValueTuple<Vector2, bool, bool> HoldOf(int hand) { }

	private static Vector2 Kept(bool left, Vector2 best, bool feels, bool touched, float grip, float deadzone, bool trustPushes) { }

	private static Vector2 Off(Vector2 stick, Vector2 at) { }

	public static Vector2 Read(XRNode hand, float deadzone = null, bool trustPushes = null) { }

	private static void Rest(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now) { }

	public static Vector2 RestOf(int hand, bool gripped = null) { }

	private static Vector2 Squeezed(int hand, Vector2 stick, Vector2 gated, float now) { }

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, float grip, float now, float deadzone, bool trustPushes = null) { }

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, float now, float deadzone) { }

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now, float deadzone, bool trustPushes = null) { }

}

