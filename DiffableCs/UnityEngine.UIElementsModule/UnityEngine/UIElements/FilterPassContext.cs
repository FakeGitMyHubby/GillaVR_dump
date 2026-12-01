namespace UnityEngine.UIElements;

public struct FilterPassContext
{
	private FilterFunction <filterFunction>k__BackingField; //Field offset: 0x0
	private int <filterPassIndex>k__BackingField; //Field offset: 0x70
	private bool <readsGamma>k__BackingField; //Field offset: 0x74
	private bool <writesGamma>k__BackingField; //Field offset: 0x75
	private float <scaledPixelsPerPoint>k__BackingField; //Field offset: 0x78

	public FilterFunction filterFunction
	{
		 get { } //Length: 16
		internal set { } //Length: 32
	}

	internal int filterPassIndex
	{
		 set { } //Length: 8
	}

	public bool readsGamma
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public float scaledPixelsPerPoint
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal bool writesGamma
	{
		 set { } //Length: 8
	}

	public FilterFunction get_filterFunction() { }

	public bool get_readsGamma() { }

	public float get_scaledPixelsPerPoint() { }

	internal void set_filterFunction(FilterFunction value) { }

	internal void set_filterPassIndex(int value) { }

	internal void set_readsGamma(bool value) { }

	internal void set_scaledPixelsPerPoint(float value) { }

	internal void set_writesGamma(bool value) { }

}

