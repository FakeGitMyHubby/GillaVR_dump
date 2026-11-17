namespace UnityEngine.ProBuilder.KdTree;

[DataContract]
internal class KdTree`2 : T, IEquatable<InstanceGPUHandle>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public Stack<KdTreeNode<TKey, TValue>> left; //Field offset: 0x0
		public Stack<KdTreeNode<TKey, TValue>> right; //Field offset: 0x0

		public <>c__DisplayClass33_0() { }

		internal void <GetEnumerator>b__0(KdTreeNode<TKey, TValue> node) { }

		internal void <GetEnumerator>b__1(KdTreeNode<TKey, TValue> node) { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	[DataMember]
	private int dimensions; //Field offset: 0x0
	[DataMember]
	private ITypeMath<TKey> typeMath; //Field offset: 0x0
	[DataMember]
	private KdTreeNode<TKey, TValue> root; //Field offset: 0x0
	[CompilerGenerated]
	private AddDuplicateBehavior <AddDuplicateBehavior>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x0

	[DataMember]
	public AddDuplicateBehavior AddDuplicateBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[DataMember]
	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public KdTree`2(int dimensions, ITypeMath<TKey> typeMath) { }

	public KdTree`2(int dimensions, ITypeMath<TKey> typeMath, AddDuplicateBehavior addDuplicateBehavior) { }

	public bool Add(TKey[] point, TValue value) { }

	private void AddNearestNeighbours(KdTreeNode<TKey, TValue> node, TKey[] target, HyperRect<TKey> rect, int depth, NearestNeighbourList<KdTreeNode<TKey, TValue>, TKey> nearestNeighbours, TKey maxSearchRadiusSquared) { }

	private void AddNodesBalanced(KdTreeNode<TKey, TValue>[] nodes, int byDimension, int fromIndex, int toIndex) { }

	private void AddNodesToList(KdTreeNode<TKey, TValue> node, List<KdTreeNode<TKey, TValue>> nodes) { }

	private void AddNodeToStringBuilder(KdTreeNode<TKey, TValue> node, StringBuilder sb, int depth) { }

	public void Balance() { }

	public void Clear() { }

	public TKey[] FindValue(TValue value) { }

	public TValue FindValueAt(TKey[] point) { }

	[CompilerGenerated]
	public AddDuplicateBehavior get_AddDuplicateBehavior() { }

	[CompilerGenerated]
	public int get_Count() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__33))]
	public IEnumerator<KdTreeNode<TKey, TValue>> GetEnumerator() { }

	public KdTreeNode<TKey, TValue>[] GetNearestNeighbours(TKey[] point, int count) { }

	public static KdTree<TKey, TValue> LoadFromFile(string filename) { }

	public KdTreeNode<TKey, TValue>[] RadialSearch(TKey[] center, TKey radius, int count) { }

	private void ReadChildNodes(KdTreeNode<TKey, TValue> removedNode) { }

	public void RemoveAt(TKey[] point) { }

	private void RemoveChildNodes(KdTreeNode<TKey, TValue> node) { }

	public void SaveToFile(string filename) { }

	[CompilerGenerated]
	private void set_AddDuplicateBehavior(AddDuplicateBehavior value) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	private void SortNodesArray(KdTreeNode<TKey, TValue>[] nodes, int byDimension, int fromIndex, int toIndex) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

	public bool TryFindValue(TValue value, out TKey[] point) { }

	public bool TryFindValueAt(TKey[] point, out TValue value) { }

}

