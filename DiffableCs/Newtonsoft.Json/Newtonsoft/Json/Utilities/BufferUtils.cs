namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(2)]
internal static class BufferUtils
{

	public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer) { }

	[NullableContext(1)]
	public static char[] RentBuffer(IArrayPool<char> bufferPool, int minSize) { }

	public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer) { }

}

