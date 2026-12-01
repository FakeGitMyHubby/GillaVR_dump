namespace UnityEngine.ProBuilder;

public struct Edge : List<ScheduledItem>
{
	public static readonly Edge Empty; //Field offset: 0x0
	public int a; //Field offset: 0x0
	public int b; //Field offset: 0x4

	private static Edge() { }

	public Edge(int a, int b) { }

	public static Edge Add(Edge a, Edge b) { }

	internal bool Contains(int index, Dictionary<int, int> lookup) { }

	public bool Contains(Edge other) { }

	public bool Contains(int index) { }

	public bool Equals(Edge other) { }

	public override bool Equals(object obj) { }

	public bool Equals(Edge other, Dictionary<int, int> lookup) { }

	public override int GetHashCode() { }

	internal static void GetIndices(IEnumerable<Edge> edges, List<int> indices) { }

	public bool IsValid() { }

	public static Edge op_Addition(Edge a, Edge b) { }

	public static Edge op_Addition(Edge a, int b) { }

	public static bool op_Equality(Edge a, Edge b) { }

	public static bool op_Inequality(Edge a, Edge b) { }

	public static Edge op_Subtraction(Edge a, int b) { }

	public static Edge op_Subtraction(Edge a, Edge b) { }

	public static Edge Subtract(Edge a, Edge b) { }

	public override string ToString() { }

}

