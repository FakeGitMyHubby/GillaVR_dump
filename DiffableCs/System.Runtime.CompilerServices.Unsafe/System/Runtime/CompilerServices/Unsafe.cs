namespace System.Runtime.CompilerServices;

public static class Unsafe
{

	[NonVersionable]
	public static void* AsPointer(ref T value) { }

	[NonVersionable]
	public static T ReadUnaligned(void* source) { }

	[NonVersionable]
	public static int SizeOf() { }

	[NonVersionable]
	public static void WriteUnaligned(void* destination, T value) { }

}

