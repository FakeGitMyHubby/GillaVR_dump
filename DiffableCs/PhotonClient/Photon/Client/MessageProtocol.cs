namespace Photon.Client;

public class MessageProtocol
{
	private static readonly float[] memFloatBlock; //Field offset: 0x0
	private static readonly byte[] memDeserialize; //Field offset: 0x8

	private static MessageProtocol() { }

	public MessageProtocol() { }

	public static void Deserialize(out short value, byte[] source, ref int offset) { }

	public static void Deserialize(out int value, byte[] source, ref int offset) { }

	public static void Deserialize(out float value, byte[] source, ref int offset) { }

	public static void Serialize(short value, byte[] target, ref int targetOffset) { }

	public static void Serialize(int value, byte[] target, ref int targetOffset) { }

	public static void Serialize(float value, byte[] target, ref int targetOffset) { }

}

