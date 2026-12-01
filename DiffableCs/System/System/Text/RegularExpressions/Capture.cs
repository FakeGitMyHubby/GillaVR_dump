namespace System.Text.RegularExpressions;

public class Capture
{
	private int <Index>k__BackingField; //Field offset: 0x10
	private int <Length>k__BackingField; //Field offset: 0x14
	private string <Text>k__BackingField; //Field offset: 0x18

	public int Index
	{
		 get { } //Length: 8
		private protected set { } //Length: 8
	}

	public int Length
	{
		 get { } //Length: 8
		private protected set { } //Length: 8
	}

	internal string Text
	{
		 get { } //Length: 8
		private protected set { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 32
	}

	internal Capture(string text, int index, int length) { }

	public int get_Index() { }

	public int get_Length() { }

	internal string get_Text() { }

	public string get_Value() { }

	internal ReadOnlySpan<char> GetLeftSubstring() { }

	internal ReadOnlySpan<char> GetRightSubstring() { }

	private protected void set_Index(int value) { }

	private protected void set_Length(int value) { }

	private protected void set_Text(string value) { }

	public override string ToString() { }

}

