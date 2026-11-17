//Type is in global namespace

public static class GillaTurn
{
	public const int Snap = null; //Field offset: 0x0
	public const int Smooth = null; //Field offset: 0x0
	public const int Off = null; //Field offset: 0x0
	private const string ModeKey = null; //Field offset: 0x0
	private const string AngleKey = null; //Field offset: 0x0
	private const string SpeedKey = null; //Field offset: 0x0
	private static bool loaded; //Field offset: 0x0
	private static int mode; //Field offset: 0x4
	private static int snapAngle; //Field offset: 0x8
	private static int smoothSpeed; //Field offset: 0xC

	public static float DegreesPerSecond
	{
		 get { } //Length: 104
	}

	public static int Mode
	{
		 get { } //Length: 92
		 set { } //Length: 112
	}

	public static int SmoothSpeed
	{
		 get { } //Length: 92
		 set { } //Length: 112
	}

	public static int SnapAngle
	{
		 get { } //Length: 92
		 set { } //Length: 128
	}

	private static GillaTurn() { }

	public static string Describe() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static float get_DegreesPerSecond() { }

	public static int get_Mode() { }

	public static int get_SmoothSpeed() { }

	public static int get_SnapAngle() { }

	private static void Load() { }

	private static void Save() { }

	public static void set_Mode(int value) { }

	public static void set_SmoothSpeed(int value) { }

	public static void set_SnapAngle(int value) { }

}

