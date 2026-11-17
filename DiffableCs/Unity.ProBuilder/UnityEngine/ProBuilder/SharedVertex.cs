namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
public sealed class SharedVertex : IComparable<T>, T, IComparable<T>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public Vector3[] positions; //Field offset: 0x10
		public SharedVertex[] sharedVertices; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal int <PickVerticesInRect>b__0(int x) { }

	}

	[FormerlySerializedAs("array")]
	[FormerlySerializedAs("m_Vertexes")]
	[SerializeField]
	private int[] m_Vertices; //Field offset: 0x10

	internal int[] arrayInternal
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 24
	}

	public bool IsReadOnly
	{
		 get { } //Length: 24
	}

	public int Item
	{
		 get { } //Length: 48
		 set { } //Length: 48
	}

	public SharedVertex(IEnumerable<int> indexes) { }

	public SharedVertex(SharedVertex sharedVertex) { }

	public void Add(int item) { }

	public void Clear() { }

	public bool Contains(int item) { }

	public void CopyTo(int[] array, int arrayIndex) { }

	internal int[] get_arrayInternal() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public int get_Item(int i) { }

	public IEnumerator<int> GetEnumerator() { }

	public static void GetSharedVertexLookup(IList<SharedVertex> sharedVertices, Dictionary<int, int> lookup) { }

	public static SharedVertex[] GetSharedVerticesWithPositions(IList<Vector3> positions) { }

	public bool Remove(int item) { }

	internal static SharedVertex[] RemoveAndShift(Dictionary<int, int> lookup, IEnumerable<int> remove) { }

	public void set_Item(int i, int value) { }

	internal static void SetCoincident(ref Dictionary<int, int> lookup, IEnumerable<int> vertices) { }

	internal void ShiftIndexes(int offset) { }

	internal static SharedVertex[] SortedRemoveAndShift(Dictionary<int, int> lookup, List<int> remove) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	internal static SharedVertex[] ToSharedVertices(IEnumerable<KeyValuePair<int, int>> lookup) { }

	private static SharedVertex[] ToSharedVertices(List<List<int>> list) { }

	public override string ToString() { }

}

