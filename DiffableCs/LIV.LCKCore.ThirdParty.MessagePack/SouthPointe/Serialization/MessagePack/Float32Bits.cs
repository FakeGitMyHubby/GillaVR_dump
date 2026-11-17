namespace SouthPointe.Serialization.MessagePack;

internal struct Float32Bits
{
	private float value; //Field offset: 0x0
	private byte byte0; //Field offset: 0x0
	private byte byte1; //Field offset: 0x1
	private byte byte2; //Field offset: 0x2
	private byte byte3; //Field offset: 0x3

	private Float32Bits(float value) { }

	internal static void GetBytes(float value, byte[] buffer) { }

	internal static float ToSingle(byte[] bigEndianBytes) { }

}

