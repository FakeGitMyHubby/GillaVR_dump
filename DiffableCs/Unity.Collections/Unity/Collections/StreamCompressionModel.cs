namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
public struct StreamCompressionModel
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <bucketOffsets>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <bucketSizes>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <decodeTable>e__FixedBuffer
	{
		public ushort FixedElementField; //Field offset: 0x0

	}

	private static class SharedStaticCompressionModel
	{
		internal static readonly SharedStatic<StreamCompressionModel> Default; //Field offset: 0x0

		private static SharedStaticCompressionModel() { }

	}

	internal static class Try_00000A48$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static int Invoke(nint state, ref Block block) { }

	}

	internal static readonly byte[] k_BucketSizes; //Field offset: 0x0
	internal const int k_AlphabetSize = null; //Field offset: 0x0
	internal const int k_MaxHuffmanSymbolLength = null; //Field offset: 0x0
	internal const int k_MaxContexts = null; //Field offset: 0x0
	internal static readonly uint[] k_BucketOffsets; //Field offset: 0x8
	internal static readonly int[] k_FirstBucketCandidate; //Field offset: 0x10
	internal static readonly byte[] k_DefaultModelData; //Field offset: 0x18
	private byte m_Initialized; //Field offset: 0x0
	[FixedBuffer(typeof(ushort), 16)]
	internal <encodeTable>e__FixedBuffer encodeTable; //Field offset: 0x2
	[FixedBuffer(typeof(ushort), 64)]
	internal <decodeTable>e__FixedBuffer decodeTable; //Field offset: 0x22
	[FixedBuffer(typeof(byte), 16)]
	internal <bucketSizes>e__FixedBuffer bucketSizes; //Field offset: 0xA2
	[FixedBuffer(typeof(uint), 16)]
	internal <bucketOffsets>e__FixedBuffer bucketOffsets; //Field offset: 0xB4

	public static StreamCompressionModel Default
	{
		 get { } //Length: 264
	}

	private static StreamCompressionModel() { }

	[IsReadOnly]
	public int CalculateBucket(uint value) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckAlphabetAndMaxCodeLength(int alphabetSize, int maxCodeLength) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckAlphabetSize(int alphabetSize) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckExceedMaxCodeLength(int length, int maxCodeLength) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckSymbolLength(NativeArray<byte> symbolLengths, int symbolLengthsOffset, int symbol, int length) { }

	private static void GenerateHuffmanCodes(NativeArray<byte> symbolCodes, int symbolCodesOffset, NativeArray<byte> symbolLengths, int symbolLengthsOffset, int alphabetSize, int maxCodeLength) { }

	private static void GenerateHuffmanDecodeTable(NativeArray<ushort> decodeTable, int decodeTableOffset, NativeArray<byte> symbolLengths, NativeArray<byte> symbolCodes, int alphabetSize, int maxCodeLength) { }

	public static StreamCompressionModel get_Default() { }

	[IsReadOnly]
	public int GetCompressedSizeInBits(uint value) { }

	private static void Initialize() { }

	private static uint ReverseBits(uint value, int num_bits) { }

}

