namespace System;

public static class Console
{
	private delegate WindowsCancelHandler
	{

		public WindowsCancelHandler(object object, nint method) { }

		public virtual bool Invoke(int keyCode) { }

	}

	internal static TextWriter stdout; //Field offset: 0x0
	private static TextWriter stderr; //Field offset: 0x8
	private static TextReader stdin; //Field offset: 0x10
	internal static bool IsRunningOnAndroid; //Field offset: 0x18
	private static Encoding inputEncoding; //Field offset: 0x20
	private static Encoding outputEncoding; //Field offset: 0x28
	private static ConsoleCancelEventHandler cancel_event; //Field offset: 0x30

	public static TextWriter Error
	{
		 get { } //Length: 88
	}

	public static ConsoleColor ForegroundColor
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public static Encoding InputEncoding
	{
		 get { } //Length: 88
	}

	public static TextWriter Out
	{
		 get { } //Length: 88
	}

	public static Encoding OutputEncoding
	{
		 get { } //Length: 88
	}

	private static Console() { }

	private static void DoConsoleCancelEvent() { }

	public static TextWriter get_Error() { }

	public static ConsoleColor get_ForegroundColor() { }

	public static Encoding get_InputEncoding() { }

	public static TextWriter get_Out() { }

	public static Encoding get_OutputEncoding() { }

	private static Stream Open(nint handle, FileAccess access, int bufferSize) { }

	public static Stream OpenStandardError(int bufferSize) { }

	public static Stream OpenStandardInput(int bufferSize) { }

	public static Stream OpenStandardOutput(int bufferSize) { }

	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	public static ConsoleKeyInfo ReadKey() { }

	public static void set_ForegroundColor(ConsoleColor value) { }

	public static void SetError(TextWriter newError) { }

	public static void SetOut(TextWriter newOut) { }

	private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding) { }

	public static void WriteLine(string format, object arg0) { }

	public static void WriteLine(string format, object arg0, object arg1, object arg2) { }

	public static void WriteLine(string value) { }

}

