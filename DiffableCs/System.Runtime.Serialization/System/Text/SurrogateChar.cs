namespace System.Text;

internal struct SurrogateChar
{
	private char lowChar; //Field offset: 0x0
	private char highChar; //Field offset: 0x2

	public int Char
	{
		 get { } //Length: 32
	}

	public char HighChar
	{
		 get { } //Length: 8
	}

	public char LowChar
	{
		 get { } //Length: 8
	}

	public SurrogateChar(int ch) { }

	public SurrogateChar(char lowChar, char highChar) { }

	public int get_Char() { }

	public char get_HighChar() { }

	public char get_LowChar() { }

}

