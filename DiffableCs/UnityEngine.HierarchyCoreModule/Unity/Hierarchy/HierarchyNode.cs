namespace Unity.Hierarchy;

public struct HierarchyNode : PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest>
{
	private static readonly HierarchyNode s_Null; //Field offset: 0x0
	private readonly int m_Id; //Field offset: 0x0
	private readonly int m_Version; //Field offset: 0x4

	public int Id
	{
		 get { } //Length: 8
	}

	public static HierarchyNode Null
	{
		 get { } //Length: 68
	}

	public int Version
	{
		 get { } //Length: 8
	}

	public HierarchyNode() { }

	public bool Equals(HierarchyNode other) { }

	public override bool Equals(object obj) { }

	public int get_Id() { }

	public static HierarchyNode get_Null() { }

	public int get_Version() { }

	public override int GetHashCode() { }

	public static bool op_Equality(in HierarchyNode lhs, in HierarchyNode rhs) { }

	public override string ToString() { }

}

