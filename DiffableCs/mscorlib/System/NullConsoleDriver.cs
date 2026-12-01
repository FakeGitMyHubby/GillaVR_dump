namespace System;

internal class NullConsoleDriver : IComparer<T>
{
	private static readonly ConsoleKeyInfo EmptyConsoleKeyInfo; //Field offset: 0x0

	public ConsoleColor ForegroundColor
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	private static NullConsoleDriver() { }

	public NullConsoleDriver() { }

	public ConsoleColor get_ForegroundColor() { }

	public ConsoleKeyInfo ReadKey(bool intercept) { }

	public void set_ForegroundColor(ConsoleColor value) { }

}

