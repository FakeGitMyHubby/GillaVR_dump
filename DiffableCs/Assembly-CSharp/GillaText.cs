//Type is in global namespace

public static class GillaText
{
	private static string packed; //Field offset: 0x0
	private static string packedKey; //Field offset: 0x8
	private static byte[] blob; //Field offset: 0x10
	private static byte[] key; //Field offset: 0x18
	private static string[] cache; //Field offset: 0x20
	private static readonly object gate; //Field offset: 0x28

	public static bool Sealed
	{
		 get { } //Length: 96
	}

	private static GillaText() { }

	private static void Boot() { }

	private static string Fill(int index) { }

	public static bool get_Sealed() { }

	public static string S(int index) { }

}

