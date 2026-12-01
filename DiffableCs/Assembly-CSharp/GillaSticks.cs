//Type is in global namespace

public static class GillaSticks
{
	private sealed class <>c__DisplayClass45_0
	{
		public int sending; //Field offset: 0x10
		public string text; //Field offset: 0x18
		public Action<bool> then; //Field offset: 0x20

		public <>c__DisplayClass45_0() { }

		internal void <Save>b__0(UpdateUserDataResult _) { }

		internal void <Save>b__1(PlayFabError error) { }

	}

	private static readonly bool[] doubted; //Field offset: 0x0
	private static readonly float[] middleAt; //Field offset: 0x8
	public static Func<int, ValueTuple<Vector2, bool, bool, float>> TestRaw; //Field offset: 0x10
	private static readonly bool[] touchWorks; //Field offset: 0x18
	private static readonly float[] touchedAt; //Field offset: 0x20
	private static readonly float[] toldAt; //Field offset: 0x28
	private static readonly Vector2[] rest; //Field offset: 0x30
	private static readonly float[] restAt; //Field offset: 0x38
	private static readonly bool[] gripped; //Field offset: 0x40
	private static readonly bool[] holding; //Field offset: 0x48
	private static readonly bool[] pushing; //Field offset: 0x50
	private static readonly Vector2[] holdBase; //Field offset: 0x58
	private static readonly float[] nearAt; //Field offset: 0x60
	private static readonly float[] squeezedAt; //Field offset: 0x68
	private static readonly float[] letGoAt; //Field offset: 0x70
	private static readonly float[] settledFrom; //Field offset: 0x78
	private static readonly float[] smallNearAt; //Field offset: 0x80
	private static readonly float[] gripLow; //Field offset: 0x88
	private static readonly float[] pushEnd; //Field offset: 0x90
	private static readonly float[] pushPeak; //Field offset: 0x98
	private static readonly Vector2[] pushWay; //Field offset: 0xA0
	private static readonly float[] pushOverAt; //Field offset: 0xA8
	public static int TestClicks; //Field offset: 0xB0
	private static readonly bool[] clickWas; //Field offset: 0xB8
	private static readonly bool[] clickNew; //Field offset: 0xC0
	private static readonly int[] clickFrame; //Field offset: 0xC8
	private static readonly List<InputDevice>[] controllers; //Field offset: 0xD0
	private static readonly int[] listedAt; //Field offset: 0xD8
	private static readonly Dictionary<ValueTuple<Type, string>, InputControl>[] controls; //Field offset: 0xE0
	private static readonly XRController[] controlsOf; //Field offset: 0xE8

	private static GillaSticks() { }

	public static bool AnyController(XRNode hand) { }

	private static float Axis(XRNode hand, InputFeatureUsage<float> usage, string control) { }

	private static bool Back(int hand, Vector2 stick, Vector2 from, float now) { }

	public static bool Believed(int hand) { }

	public static bool Button(XRNode hand, InputFeatureUsage<bool> usage, string control) { }

	public static bool Click(XRNode hand) { }

	public static bool Clicked(XRNode hand) { }

	private static T Control(XRController c, int h, string name) { }

	private static List<InputDevice> Controllers(XRNode hand) { }

	public static Vector2 Dead(Vector2 stick, float deadzone) { }

	private static void Doubt(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now) { }

	private static void Forget() { }

	public static void ForgetTouch() { }

	public static Vector2 Gate(int hand, Vector2 stick, bool feels, bool touched, float now, bool gripped = null, bool trustPushes = null) { }

	public static float Grip(XRNode hand) { }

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

	public static bool Tracked(XRNode hand) { }

	public static float Trigger(XRNode hand) { }

}

