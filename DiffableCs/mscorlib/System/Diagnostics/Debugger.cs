namespace System.Diagnostics;

[ComVisible(True)]
public sealed class Debugger
{
	public static readonly string DefaultCategory; //Field offset: 0x0

	public static bool IsAttached
	{
		 get { } //Length: 76
	}

	private static Debugger() { }

	public static void Break() { }

	public static bool get_IsAttached() { }

	private static bool IsAttached_internal() { }

	public static bool IsLogging() { }

	public static void Log(int level, string category, string message) { }

	private static void Log_icall(int level, ref string category, ref string message) { }

	public static void NotifyOfCrossThreadDependency() { }

}

