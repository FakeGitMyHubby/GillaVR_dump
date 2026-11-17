namespace System;

internal class WindowsConsoleDriver : T
{
	private nint inputHandle; //Field offset: 0x10
	private nint outputHandle; //Field offset: 0x18
	private short defaultAttribute; //Field offset: 0x20

	public ConsoleColor ForegroundColor
	{
		 get { } //Length: 48
		 set { } //Length: 76
	}

	public WindowsConsoleDriver() { }

	public ConsoleColor get_ForegroundColor() { }

	private static short GetAttrForeground(int attr, ConsoleColor color) { }

	private static bool GetConsoleScreenBufferInfo(nint handle, out ConsoleScreenBufferInfo info) { }

	private static ConsoleColor GetForeground(short attr) { }

	private static nint GetStdHandle(Handles handle) { }

	private static bool IsModifierKey(short virtualKeyCode) { }

	private static bool ReadConsoleInput(nint handle, out InputRecord record, int length, out int nread) { }

	public ConsoleKeyInfo ReadKey(bool intercept) { }

	public void set_ForegroundColor(ConsoleColor value) { }

	private static bool SetConsoleTextAttribute(nint handle, short attribute) { }

}

