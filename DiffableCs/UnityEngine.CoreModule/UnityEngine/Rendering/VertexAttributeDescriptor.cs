namespace UnityEngine.Rendering;

[UsedByNativeCode]
public struct VertexAttributeDescriptor : AlignOfHelper<UnsafeList<GPUInstanceIndex>>
{
	[CompilerGenerated]
	private VertexAttribute <attribute>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private VertexAttributeFormat <format>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private int <dimension>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <stream>k__BackingField; //Field offset: 0xC

	public VertexAttribute attribute
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int dimension
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VertexAttributeFormat format
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int stream
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VertexAttributeDescriptor(VertexAttribute attribute = null, VertexAttributeFormat format = null, int dimension = null, int stream = null) { }

	public override bool Equals(object other) { }

	public bool Equals(VertexAttributeDescriptor other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public VertexAttribute get_attribute() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_dimension() { }

	[CompilerGenerated]
	[IsReadOnly]
	public VertexAttributeFormat get_format() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_stream() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	public void set_attribute(VertexAttribute value) { }

	[CompilerGenerated]
	public void set_dimension(int value) { }

	[CompilerGenerated]
	public void set_format(VertexAttributeFormat value) { }

	[CompilerGenerated]
	public void set_stream(int value) { }

	public override string ToString() { }

}

