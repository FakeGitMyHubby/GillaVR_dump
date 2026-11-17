namespace SouthPointe.Serialization.MessagePack;

internal struct Float64Bits
{
	private double value; //Field offset: 0x0
	private byte byte0; //Field offset: 0x0
	private byte byte1; //Field offset: 0x1
	private byte byte2; //Field offset: 0x2
	private byte byte3; //Field offset: 0x3
	private byte byte4; //Field offset: 0x4
	private byte byte5; //Field offset: 0x5
	private byte byte6; //Field offset: 0x6
	private byte byte7; //Field offset: 0x7

	private Float64Bits(double value) { }

	internal static void GetBytes(double value, byte[] buffer) { }

	internal static double ToDouble(byte[] bigEndianBytes) { }

}

