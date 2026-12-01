namespace Fusion;

public sealed class MaxStringByteCountAttribute : DrawerPropertyAttribute
{
	private readonly int <ByteCount>k__BackingField; //Field offset: 0x18
	private readonly string <Encoding>k__BackingField; //Field offset: 0x20

	public int ByteCount
	{
		 get { } //Length: 8
	}

	public string Encoding
	{
		 get { } //Length: 8
	}

	public MaxStringByteCountAttribute(int count, string encoding) { }

	public int get_ByteCount() { }

	public string get_Encoding() { }

}

