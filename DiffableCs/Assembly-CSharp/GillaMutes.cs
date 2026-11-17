//Type is in global namespace

public static class GillaMutes
{
	private const string Key = null; //Field offset: 0x0
	private const int MostKept = null; //Field offset: 0x0
	private static List<string> ids; //Field offset: 0x0
	private static HashSet<string> set; //Field offset: 0x8

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static bool IsMuted(string id) { }

	private static void Load() { }

	public static bool Set(string id, bool now) { }

	public static bool Toggle(string id) { }

}

