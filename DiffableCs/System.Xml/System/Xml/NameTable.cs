namespace System.Xml;

public class NameTable : XmlNameTable
{
	internal struct VirtualAttribute
	{
		internal string name; //Field offset: 0x0
		internal string value; //Field offset: 0x8

		internal VirtualAttribute(string name, string value) { }

	}

	private Entry[] entries; //Field offset: 0x10
	private int count; //Field offset: 0x18
	private int mask; //Field offset: 0x1C
	private int hashCodeRandomizer; //Field offset: 0x20

	public NameTable() { }

	public override string Add(string key) { }

	public override string Add(char[] key, int start, int len) { }

	private string AddEntry(string str, int hashCode) { }

	public override string Get(string value) { }

	public override string Get(char[] key, int start, int len) { }

	private void Grow() { }

	private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length) { }

}

