namespace UnityEngine.UIElements.Layout;

internal struct LayoutComputedData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Initialize>b__9_0(object _, EventArgs __) { }

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Border>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Dimensions>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Margin>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <MeasuredDimensions>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Padding>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[FixedBuffer(typeof(float), 4)]
	public <Position>e__FixedBuffer Position; //Field offset: 0x0
	[FixedBuffer(typeof(float), 2)]
	public <Dimensions>e__FixedBuffer Dimensions; //Field offset: 0x10
	[FixedBuffer(typeof(float), 6)]
	public <Margin>e__FixedBuffer Margin; //Field offset: 0x18
	[FixedBuffer(typeof(float), 6)]
	public <Border>e__FixedBuffer Border; //Field offset: 0x30
	[FixedBuffer(typeof(float), 6)]
	public <Padding>e__FixedBuffer Padding; //Field offset: 0x48
	public LayoutDirection Direction; //Field offset: 0x60
	public uint ComputedFlexBasisGeneration; //Field offset: 0x64
	public float ComputedFlexBasis; //Field offset: 0x68
	public bool HadOverflow; //Field offset: 0x6C
	public uint GenerationCount; //Field offset: 0x70
	public LayoutDirection LastParentDirection; //Field offset: 0x74
	public float LastPointScaleFactor; //Field offset: 0x78
	[FixedBuffer(typeof(float), 2)]
	public <MeasuredDimensions>e__FixedBuffer MeasuredDimensions; //Field offset: 0x7C

	public float* BorderBuffer
	{
		 get { } //Length: 8
	}

	public static LayoutComputedData Default
	{
		 get { } //Length: 356
	}

	public float* MarginBuffer
	{
		 get { } //Length: 8
	}

	public float* PaddingBuffer
	{
		 get { } //Length: 8
	}

	public float* get_BorderBuffer() { }

	public static LayoutComputedData get_Default() { }

	public float* get_MarginBuffer() { }

	public float* get_PaddingBuffer() { }

}

