namespace Fusion;

[Extension]
internal static class HashCodeUtilities
{
	public const int InitialHash = null; //Field offset: 0x0

	public static int CombineHashCodes(int a, int b) { }

	public static int CombineHashCodes(int a, int b, int c) { }

	public static int GetArrayHashCode(T* ptr, int length, int initialHash = null) { }

	public static int GetHashCodeDeterministic(byte[] data, int initialHash = null) { }

	public static int GetHashCodeDeterministic(string data, int initialHash = null) { }

	public static int GetHashCodeDeterministic(T data, int initialHash = null) { }

	public static int GetHashCodeDeterministic(T* data, int initialHash = null) { }

	[Extension]
	public static int GetHashDeterministic(string str, int initialHash = null) { }

	[Extension]
	internal static int GetHashDeterministicInternal(string str, int len, int initialHash) { }

}

