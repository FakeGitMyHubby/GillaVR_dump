namespace Unity.Hierarchy;

public struct HierarchyNodeType : T
{
	private static readonly HierarchyNodeType s_Null; //Field offset: 0x0
	private readonly int m_Id; //Field offset: 0x0

	public int Id
	{
		 get { } //Length: 8
	}

	public static HierarchyNodeType Null
	{
		 get { } //Length: 68
	}

	public bool Equals(HierarchyNodeType other) { }

	public override bool Equals(object obj) { }

	public int get_Id() { }

	public static HierarchyNodeType get_Null() { }

	public override int GetHashCode() { }

	public static bool op_Equality(in HierarchyNodeType lhs, in HierarchyNodeType rhs) { }

	public override string ToString() { }

}

