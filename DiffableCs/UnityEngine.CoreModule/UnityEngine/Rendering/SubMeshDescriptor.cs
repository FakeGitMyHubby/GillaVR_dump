namespace UnityEngine.Rendering;

public struct SubMeshDescriptor
{
	private Bounds <bounds>k__BackingField; //Field offset: 0x0
	private MeshTopology <topology>k__BackingField; //Field offset: 0x18
	private int <indexStart>k__BackingField; //Field offset: 0x1C
	private int <indexCount>k__BackingField; //Field offset: 0x20
	private int <baseVertex>k__BackingField; //Field offset: 0x24
	private int <firstVertex>k__BackingField; //Field offset: 0x28
	private int <vertexCount>k__BackingField; //Field offset: 0x2C

	public int baseVertex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Bounds bounds
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public int firstVertex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int indexCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int indexStart
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MeshTopology topology
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int vertexCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SubMeshDescriptor(int indexStart, int indexCount, MeshTopology topology = null) { }

	public int get_baseVertex() { }

	public Bounds get_bounds() { }

	public int get_firstVertex() { }

	public int get_indexCount() { }

	public int get_indexStart() { }

	public MeshTopology get_topology() { }

	public int get_vertexCount() { }

	public void set_baseVertex(int value) { }

	public void set_bounds(Bounds value) { }

	public void set_firstVertex(int value) { }

	public void set_indexCount(int value) { }

	public void set_indexStart(int value) { }

	public void set_topology(MeshTopology value) { }

	public void set_vertexCount(int value) { }

	public override string ToString() { }

}

