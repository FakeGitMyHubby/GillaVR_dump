namespace System.Net.Mime;

internal class Base64WriteStateInfo : WriteStateInfoBase
{
	private int <Padding>k__BackingField; //Field offset: 0x38
	private byte <LastBits>k__BackingField; //Field offset: 0x3C

	internal byte LastBits
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int Padding
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Base64WriteStateInfo() { }

	internal byte get_LastBits() { }

	internal int get_Padding() { }

	internal void set_LastBits(byte value) { }

	internal void set_Padding(int value) { }

}

