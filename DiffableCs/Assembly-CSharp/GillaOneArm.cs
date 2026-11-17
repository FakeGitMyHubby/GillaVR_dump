//Type is in global namespace

public static class GillaOneArm
{
	private static readonly int[] restFrame; //Field offset: 0x0

	private static GillaOneArm() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static void Rest(int hand) { }

	public static bool Resting(int hand) { }

}

