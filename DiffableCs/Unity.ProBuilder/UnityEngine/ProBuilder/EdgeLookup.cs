namespace UnityEngine.ProBuilder;

public struct EdgeLookup : IComparable<TValueType>
{
	[Flags]
	private enum OutCode : int
	{
		Inside = null,
		Left = null,
		Right = null,
		Bottom = null,
		Top = null,
	}

	private Edge m_Local; //Field offset: 0x0
	private Edge m_Common; //Field offset: 0x8

	public Edge common
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Edge local
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EdgeLookup(Edge common, Edge local) { }

	public EdgeLookup(int cx, int cy, int x, int y) { }

	public bool Equals(EdgeLookup other) { }

	public override bool Equals(object obj) { }

	public Edge get_common() { }

	public Edge get_local() { }

	public static IEnumerable<EdgeLookup> GetEdgeLookup(IEnumerable<Edge> edges, Dictionary<int, int> lookup) { }

	public static HashSet<EdgeLookup> GetEdgeLookupHashSet(IEnumerable<Edge> edges, Dictionary<int, int> lookup) { }

	public override int GetHashCode() { }

	public static bool op_Equality(EdgeLookup a, EdgeLookup b) { }

	public static bool op_Inequality(EdgeLookup a, EdgeLookup b) { }

	public void set_common(Edge value) { }

	public void set_local(Edge value) { }

	public override string ToString() { }

}

