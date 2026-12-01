//Type is in global namespace

public static class GillaBackoff
{
	private static readonly Random random; //Field offset: 0x0

	private static GillaBackoff() { }

	public static float Range(float min, float max) { }

	public static float Retry(int fails, float first, float most) { }

	public static float Sooner(float seconds, float share = null) { }

	public static float Spread(float seconds, float share = null) { }

}

