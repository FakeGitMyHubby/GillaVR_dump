namespace UnityEngine.Rendering;

internal struct GPUInstanceIndex : T, IEnumerable<TSource>
{
	public static readonly GPUInstanceIndex Invalid; //Field offset: 0x0
	[CompilerGenerated]
	private int <index>k__BackingField; //Field offset: 0x0

	public int index
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool valid
	{
		 get { } //Length: 92
	}

	private static GPUInstanceIndex() { }

	public int CompareTo(GPUInstanceIndex other) { }

	public static GPUInstanceIndex Create(int index) { }

	public bool Equals(GPUInstanceIndex other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_index() { }

	public bool get_valid() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_index(int value) { }

}

