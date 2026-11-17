namespace Unity.Burst;

internal static class SharedStatic
{
	public struct FormatOptions
	{
		public NumberFormatKind Kind; //Field offset: 0x0
		public sbyte AlignAndSize; //Field offset: 0x1
		public byte Specifier; //Field offset: 0x2
		public bool Lowercase; //Field offset: 0x3

		public bool Uppercase
		{
			 get { } //Length: 16
		}

		public FormatOptions(NumberFormatKind kind, sbyte alignAndSize, byte specifier, bool lowercase) { }

		public int EncodeToRaw() { }

		public bool get_Uppercase() { }

		public int GetBase() { }

		public override string ToString() { }

	}


	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckResult(void* result) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void CheckSizeOf(uint sizeOf) { }

	[Preserve]
	public static void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment) { }

}

