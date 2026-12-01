namespace System.Runtime.CompilerServices;

public static class Unsafe
{

	public static void* AsPointer(ref T value) { }

	public static T ReadUnaligned(void* source) { }

	public static int SizeOf() { }

	public static void WriteUnaligned(void* destination, T value) { }

}

