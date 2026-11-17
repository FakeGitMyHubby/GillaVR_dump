namespace UnityEngine.UIElements;

public struct FilterPassContext
{
	[CompilerGenerated]
	private FilterFunction <filterFunction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <filterPassIndex>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <readsGamma>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private bool <writesGamma>k__BackingField; //Field offset: 0x75
	[CompilerGenerated]
	private float <scaledPixelsPerPoint>k__BackingField; //Field offset: 0x78

	public FilterFunction filterFunction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 16
		[CompilerGenerated]
		internal set { } //Length: 32
	}

	internal int filterPassIndex
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool readsGamma
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public float scaledPixelsPerPoint
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool writesGamma
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public FilterFunction get_filterFunction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_readsGamma() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_scaledPixelsPerPoint() { }

	[CompilerGenerated]
	internal void set_filterFunction(FilterFunction value) { }

	[CompilerGenerated]
	internal void set_filterPassIndex(int value) { }

	[CompilerGenerated]
	internal void set_readsGamma(bool value) { }

	[CompilerGenerated]
	internal void set_scaledPixelsPerPoint(float value) { }

	[CompilerGenerated]
	internal void set_writesGamma(bool value) { }

}

