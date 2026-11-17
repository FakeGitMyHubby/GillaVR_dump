namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
internal static class UnsafeTextExtensions
{

	[Extension]
	public static UnsafeList<byte> AsUnsafeListOfBytes(ref UnsafeText text) { }

	[Extension]
	public static UnsafeList<byte> AsUnsafeListOfBytesRO(UnsafeText text) { }

}

