namespace System;

internal static class ConsoleDriver
{
	internal static IConsoleDriver driver; //Field offset: 0x0
	private static bool is_console; //Field offset: 0x8
	private static bool called_isatty; //Field offset: 0x9

	public static ConsoleColor ForegroundColor
	{
		 get { } //Length: 200
		 set { } //Length: 312
	}

	public static bool IsConsole
	{
		 get { } //Length: 320
	}

	private static ConsoleDriver() { }

	private static IConsoleDriver CreateNullConsoleDriver() { }

	private static IConsoleDriver CreateTermInfoDriver(string term) { }

	private static IConsoleDriver CreateWindowsConsoleDriver() { }

	public static ConsoleColor get_ForegroundColor() { }

	public static bool get_IsConsole() { }

	internal static int InternalKeyAvailable(int ms_timeout) { }

	private static bool Isatty(nint handle) { }

	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	public static void set_ForegroundColor(ConsoleColor value) { }

	internal static bool SetEcho(bool wantEcho) { }

	internal static bool TtySetup(string keypadXmit, string teardown, out byte[] control_characters, out int* address) { }

}

