namespace Unity.Hierarchy;

public struct HierarchyFlattenedNode : T
{
	private static readonly HierarchyFlattenedNode s_Null; //Field offset: 0x0
	private readonly HierarchyNode m_Node; //Field offset: 0x0
	private readonly HierarchyNodeType m_Type; //Field offset: 0x8
	private readonly int m_Version; //Field offset: 0xC
	private readonly int m_ParentOffset; //Field offset: 0x10
	private readonly int m_NextSiblingOffset; //Field offset: 0x14
	private readonly int m_ChildIndex; //Field offset: 0x18
	private readonly int m_ChildrenCount; //Field offset: 0x1C
	private readonly int m_Depth; //Field offset: 0x20

	public HierarchyNode Node
	{
		 get { } //Length: 8
	}

	public static HierarchyFlattenedNode Null
	{
		 get { } //Length: 68
	}

	public HierarchyFlattenedNode() { }

	public bool Equals(HierarchyFlattenedNode other) { }

	public override bool Equals(object obj) { }

	public HierarchyNode get_Node() { }

	public static HierarchyFlattenedNode get_Null() { }

	public override int GetHashCode() { }

	public static bool op_Equality(in HierarchyFlattenedNode lhs, in HierarchyFlattenedNode rhs) { }

	public override string ToString() { }

}

