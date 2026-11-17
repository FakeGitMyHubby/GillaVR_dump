//Type is in global namespace

public static class GillaVoiceVolume
{
	private const string Key = null; //Field offset: 0x0
	public const int Most = null; //Field offset: 0x0
	public const int Step = null; //Field offset: 0x0
	private static bool loaded; //Field offset: 0x0
	private static int percent; //Field offset: 0x4
	private static float factor; //Field offset: 0x8

	public static float Factor
	{
		 get { } //Length: 104
	}

	public static int Percent
	{
		 get { } //Length: 92
		 set { } //Length: 192
	}

	private static GillaVoiceVolume() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static float get_Factor() { }

	public static int get_Percent() { }

	public static void Ready() { }

	public static void set_Percent(int value) { }

}

