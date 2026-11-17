namespace System.Globalization;

[ComVisible(True)]
public class StringInfo
{
	[OptionalField(VersionAdded = 2)]
	private string m_str; //Field offset: 0x10
	private int[] m_indexes; //Field offset: 0x18

	private int[] Indexes
	{
		 get { } //Length: 84
	}

	public int LengthInTextElements
	{
		 get { } //Length: 44
	}

	public string String
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	public StringInfo() { }

	public StringInfo(string value) { }

	[ComVisible(False)]
	public override bool Equals(object value) { }

	private int[] get_Indexes() { }

	public int get_LengthInTextElements() { }

	public string get_String() { }

	internal static int GetCurrentTextElementLen(string str, int index, int len, ref UnicodeCategory ucCurrent, ref int currentCharCount) { }

	[ComVisible(False)]
	public override int GetHashCode() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	public static int[] ParseCombiningCharacters(string str) { }

	public void set_String(string value) { }

}

