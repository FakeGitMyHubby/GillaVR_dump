namespace UnityEngine.Rendering;

public struct VertexAttributeDescriptor : T
{
	private VertexAttribute <attribute>k__BackingField; //Field offset: 0x0
	private VertexAttributeFormat <format>k__BackingField; //Field offset: 0x4
	private int <dimension>k__BackingField; //Field offset: 0x8
	private int <stream>k__BackingField; //Field offset: 0xC

	public VertexAttribute attribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int dimension
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VertexAttributeFormat format
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int stream
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VertexAttributeDescriptor(VertexAttribute attribute = null, VertexAttributeFormat format = null, int dimension = null, int stream = null) { }

	public override bool Equals(object other) { }

	public bool Equals(VertexAttributeDescriptor other) { }

	public VertexAttribute get_attribute() { }

	public int get_dimension() { }

	public VertexAttributeFormat get_format() { }

	public int get_stream() { }

	public override int GetHashCode() { }

	public void set_attribute(VertexAttribute value) { }

	public void set_dimension(int value) { }

	public void set_format(VertexAttributeFormat value) { }

	public void set_stream(int value) { }

	public override string ToString() { }

}

