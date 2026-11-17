namespace System.Runtime;

internal static class RuntimeImports
{

	internal static void Memmove(byte* dest, byte* src, uint len) { }

	internal static void Memmove_wbarrier(byte* dest, byte* src, uint len, nint type_handle) { }

	internal static void RhZeroMemory(ref byte b, ulong byteLength) { }

	private static void ZeroMemory(void* p, uint byteLength) { }

}

