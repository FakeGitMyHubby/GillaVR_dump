namespace UnityEngine.Rendering;

internal struct GPUComponentHandle : IEnumerable<TSource>, T
{
	public static readonly GPUComponentHandle Invalid; //Field offset: 0x0
	[CompilerGenerated]
	private short <index>k__BackingField; //Field offset: 0x0

	public short index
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

	private static GPUComponentHandle() { }

	public int CompareTo(GPUComponentHandle other) { }

	public static GPUComponentHandle Create(short index) { }

	public bool Equals(GPUComponentHandle other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public short get_index() { }

	public bool get_valid() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_index(short value) { }

}

