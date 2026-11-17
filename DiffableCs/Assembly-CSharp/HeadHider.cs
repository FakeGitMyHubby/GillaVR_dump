//Type is in global namespace

public static class HeadHider
{
	public static readonly string[] HeadBones; //Field offset: 0x0

	private static HeadHider() { }

	[CompilerGenerated]
	internal static long <BuildCapped>g__Key|1_0(int a, int b) { }

	public static Mesh BuildCapped(Mesh src, Transform[] bones, string[] cut, float threshold) { }

	public static Mesh BuildHeadless(Mesh src, Transform[] bones, float threshold = null) { }

	public static Mesh BuildHeadless(Mesh src, Transform[] bones, string[] cut, float threshold) { }

}

