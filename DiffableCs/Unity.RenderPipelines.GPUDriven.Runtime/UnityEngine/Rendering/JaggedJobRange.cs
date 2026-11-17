namespace UnityEngine.Rendering;

internal struct JaggedJobRange
{
	public int sectionIndex; //Field offset: 0x0
	public int localStart; //Field offset: 0x4
	public int absoluteStart; //Field offset: 0x8
	public int length; //Field offset: 0xC

	public int absoluteEnd
	{
		 get { } //Length: 12
	}

	public int localEnd
	{
		 get { } //Length: 16
	}

	private static NativeList<JaggedJobRange> ComputeRanges(JaggedSpan<T> jaggedSpan, int batchSizeHint, bool canExceedBatchSizeHint, Allocator allocator) { }

	public static NativeList<JaggedJobRange> FromSpanWithMaxBatchSize(JaggedSpan<T> jaggedSpan, int maxBatchSize, Allocator allocator) { }

	public static NativeList<JaggedJobRange> FromSpanWithRelaxedBatchSize(JaggedSpan<T> jaggedSpan, int batchSizeHint, Allocator allocator) { }

	public int get_absoluteEnd() { }

	public int get_localEnd() { }

}

