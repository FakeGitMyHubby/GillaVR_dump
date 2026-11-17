namespace System;

internal interface IConsoleDriver
{

	public ConsoleColor ForegroundColor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ConsoleColor get_ForegroundColor() { }

	public ConsoleKeyInfo ReadKey(bool intercept) { }

	public void set_ForegroundColor(ConsoleColor value) { }

}

