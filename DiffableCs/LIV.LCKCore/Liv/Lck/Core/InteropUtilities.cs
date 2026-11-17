namespace Liv.Lck.Core;

public static class InteropUtilities
{

	public static nint AllocateUnmanagedArray(IReadOnlyCollection<nint> ptrs) { }

	public static IReadOnlyCollection<nint> AllocateUnmanagedStringPointers(IEnumerable<string> strings, Encoding targetEncoding) { }

	public static byte[] CopyUnmanagedByteArray(nint byteArrayStartPtr, int byteArrayLength) { }

	public static void Free(nint ptr) { }

	public static nint StringToUTF8Pointer(string str) { }

	public static string UTF8PointerToString(nint ptr) { }

}

