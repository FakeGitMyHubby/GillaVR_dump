namespace Photon.Realtime;

internal static class CustomTypesUnity
{
	private const int SizeV2 = null; //Field offset: 0x0
	private const int SizeV3 = null; //Field offset: 0x0
	private const int SizeQuat = null; //Field offset: 0x0
	private static readonly byte[] memVector3; //Field offset: 0x0
	private static readonly byte[] memVector2; //Field offset: 0x8
	private static readonly byte[] memQuarternion; //Field offset: 0x10

	private static CustomTypesUnity() { }

	private static object DeserializeQuaternion(StreamBuffer inStream, short length) { }

	private static object DeserializeVector2(StreamBuffer inStream, short length) { }

	private static object DeserializeVector3(StreamBuffer inStream, short length) { }

	internal static void Register() { }

	private static short SerializeQuaternion(StreamBuffer outStream, object customobject) { }

	private static short SerializeVector2(StreamBuffer outStream, object customobject) { }

	private static short SerializeVector3(StreamBuffer outStream, object customobject) { }

}

