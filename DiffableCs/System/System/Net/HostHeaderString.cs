namespace System.Net;

internal class HostHeaderString
{
	private bool m_Converted; //Field offset: 0x10
	private string m_String; //Field offset: 0x18
	private byte[] m_Bytes; //Field offset: 0x20

	internal int ByteCount
	{
		 get { } //Length: 36
	}

	internal byte[] Bytes
	{
		 get { } //Length: 24
	}

	internal string String
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	internal HostHeaderString() { }

	internal HostHeaderString(string s) { }

	private void Convert() { }

	internal void Copy(byte[] destBytes, int destByteIndex) { }

	internal int get_ByteCount() { }

	internal byte[] get_Bytes() { }

	internal string get_String() { }

	private void Init(string s) { }

	internal void set_String(string value) { }

}

