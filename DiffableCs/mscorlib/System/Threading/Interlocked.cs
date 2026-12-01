namespace System.Threading;

public static class Interlocked
{

	public static int Add(ref int location1, int value) { }

	public static long Add(ref long location1, long value) { }

	public static int CompareExchange(ref int location1, int value, int comparand) { }

	internal static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded) { }

	private static void CompareExchange(ref object location1, ref object value, ref object comparand, ref object result) { }

	public static object CompareExchange(ref object location1, object value, object comparand) { }

	public static float CompareExchange(ref float location1, float value, float comparand) { }

	public static long CompareExchange(ref long location1, long value, long comparand) { }

	public static nint CompareExchange(ref nint location1, nint value, nint comparand) { }

	public static double CompareExchange(ref double location1, double value, double comparand) { }

	public static TState CompareExchange(ref TState location1, TState value, TState comparand) { }

	public static int Decrement(ref int location) { }

	public static TState Exchange(ref TState location1, TState value) { }

	public static double Exchange(ref double location1, double value) { }

	public static nint Exchange(ref nint location1, nint value) { }

	public static long Exchange(ref long location1, long value) { }

	public static float Exchange(ref float location1, float value) { }

	private static void Exchange(ref object location1, ref object value, ref object result) { }

	public static int Exchange(ref int location1, int value) { }

	public static object Exchange(ref object location1, object value) { }

	public static long Increment(ref long location) { }

	public static int Increment(ref int location) { }

	public static void MemoryBarrier() { }

	public static long Read(ref long location) { }

}

