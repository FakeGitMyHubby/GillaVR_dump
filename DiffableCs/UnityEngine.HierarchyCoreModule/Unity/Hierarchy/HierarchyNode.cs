namespace Unity.Hierarchy;

[IsReadOnly]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyNode.h")]
public struct HierarchyNode : T
{
	private static readonly HierarchyNode s_Null; //Field offset: 0x0
	private readonly int m_Id; //Field offset: 0x0
	private readonly int m_Version; //Field offset: 0x4

	public int Id
	{
		 get { } //Length: 8
	}

	[IsReadOnly]
	public static HierarchyNode Null
	{
		 get { } //Length: 68
	}

	public int Version
	{
		 get { } //Length: 8
	}

	public HierarchyNode() { }

	[ExcludeFromDocs]
	public bool Equals(HierarchyNode other) { }

	[ExcludeFromDocs]
	public override bool Equals(object obj) { }

	public int get_Id() { }

	public static HierarchyNode get_Null() { }

	public int get_Version() { }

	[ExcludeFromDocs]
	public override int GetHashCode() { }

	[ExcludeFromDocs]
	public static bool op_Equality(in HierarchyNode lhs, in HierarchyNode rhs) { }

	[ExcludeFromDocs]
	public override string ToString() { }

}

