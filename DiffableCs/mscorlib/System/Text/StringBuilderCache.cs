namespace System.Text;

internal static class StringBuilderCache
{
	private static StringBuilder t_cachedInstance; //Field offset: 0x80000000

	public static StringBuilder Acquire(int capacity = null) { }

	public static string GetStringAndRelease(StringBuilder sb) { }

	public static void Release(StringBuilder sb) { }

}

