namespace Fusion;

public static class ReadWriteUtils
{
	public const float ACCURACY = null; //Field offset: 0x0

	public static float ReadFloat(int* data) { }

	public static Quaternion ReadQuaternion(int* data) { }

	public static Vector2 ReadVector2(int* data) { }

	public static Vector3 ReadVector3(int* data) { }

	public static Vector4 ReadVector4(int* data) { }

	public static void WriteFloat(int* data, float f) { }

	public static void WriteQuaternion(int* data, Quaternion value) { }

	public static void WriteVector2(int* data, Vector2 value) { }

	public static void WriteVector3(int* data, Vector3 value) { }

	public static void WriteVector4(int* data, Vector4 value) { }

}

