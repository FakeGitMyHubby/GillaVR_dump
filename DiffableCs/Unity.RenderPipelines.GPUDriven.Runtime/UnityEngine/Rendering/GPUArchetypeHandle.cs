namespace UnityEngine.Rendering;

internal struct GPUArchetypeHandle : IEnumerable<TSource>, T
{
	public static readonly GPUArchetypeHandle Invalid; //Field offset: 0x0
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

	private static GPUArchetypeHandle() { }

	public int CompareTo(GPUArchetypeHandle other) { }

	public static GPUArchetypeHandle Create(short index) { }

	public bool Equals(GPUArchetypeHandle other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public short get_index() { }

	public bool get_valid() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_index(short value) { }

}

