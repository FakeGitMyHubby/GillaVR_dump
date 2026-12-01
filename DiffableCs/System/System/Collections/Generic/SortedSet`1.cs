namespace System.Collections.Generic;

public class SortedSet`1 : T, IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>
{
	private sealed class <>c__DisplayClass52_0
	{
		public int index; //Field offset: 0x0
		public int count; //Field offset: 0x0
		public T[] array; //Field offset: 0x0

		public <>c__DisplayClass52_0() { }

		internal bool <CopyTo>b__0(Node<T> node) { }

	}

	public struct Enumerator : IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>
	{
		private static readonly Node<TValue> s_dummyNode; //Field offset: 0x0
		private SortedSet<TValue> _tree; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private Stack<Node<TValue>> _stack; //Field offset: 0x0
		private Node<TValue> _current; //Field offset: 0x0
		private bool _reverse; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 56
		}

		internal bool NotStartedOrEnded
		{
			 get { } //Length: 16
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		private static Enumerator() { }

		internal Enumerator(SortedSet<TValue> set) { }

		internal Enumerator(SortedSet<TValue> set, bool reverse) { }

		public void Dispose() { }

		public TValue get_Current() { }

		internal bool get_NotStartedOrEnded() { }

		private void Initialize() { }

		public bool MoveNext() { }

		internal void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

		private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	internal sealed class Node
	{
		private TKey <Item>k__BackingField; //Field offset: 0x0
		private Node<TKey> <Left>k__BackingField; //Field offset: 0x0
		private Node<TKey> <Right>k__BackingField; //Field offset: 0x0
		private NodeColor <Color>k__BackingField; //Field offset: 0x0

		public NodeColor Color
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool Is2Node
		{
			 get { } //Length: 160
		}

		public bool Is4Node
		{
			 get { } //Length: 140
		}

		public bool IsBlack
		{
			 get { } //Length: 16
		}

		public bool IsRed
		{
			 get { } //Length: 16
		}

		public TKey Item
		{
			 get { } //Length: 12
			 set { } //Length: 20
		}

		public Node<TKey> Left
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Node<TKey> Right
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Node(TKey item, NodeColor color) { }

		public void ColorBlack() { }

		public void ColorRed() { }

		public NodeColor get_Color() { }

		public bool get_Is2Node() { }

		public bool get_Is4Node() { }

		public bool get_IsBlack() { }

		public bool get_IsRed() { }

		public TKey get_Item() { }

		public Node<TKey> get_Left() { }

		public Node<TKey> get_Right() { }

		public TreeRotation GetRotation(Node<TKey> current, Node<TKey> sibling) { }

		public Node<TKey> GetSibling(Node<TKey> node) { }

		public static bool IsNonNullRed(Node<TKey> node) { }

		public static bool IsNullOrBlack(Node<TKey> node) { }

		public void Merge2Nodes() { }

		public void ReplaceChild(Node<TKey> child, Node<TKey> newChild) { }

		public Node<TKey> Rotate(TreeRotation rotation) { }

		public Node<TKey> RotateLeft() { }

		public Node<TKey> RotateLeftRight() { }

		public Node<TKey> RotateRight() { }

		public Node<TKey> RotateRightLeft() { }

		public void set_Color(NodeColor value) { }

		public void set_Item(TKey value) { }

		public void set_Left(Node<TKey> value) { }

		public void set_Right(Node<TKey> value) { }

		public void Split4Node() { }

	}

	private sealed class ValueList : T, IEquatable<T>, T, IEquatable<T>, T
	{
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 24
		}

		public bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public TValue Item
		{
			 get { } //Length: 32
			 set { } //Length: 72
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		internal ValueList(SortedList<TKey, TValue> dictionary) { }

		public void Add(TValue key) { }

		public void Clear() { }

		public bool Contains(TValue value) { }

		public void CopyTo(TValue[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TValue get_Item(int index) { }

		public IEnumerator<TValue> GetEnumerator() { }

		public int IndexOf(TValue value) { }

		public void Insert(int index, TValue value) { }

		public bool Remove(TValue value) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, TValue value) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private Node<T> root; //Field offset: 0x0
	private IComparer<T> comparer; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private int version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private SerializationInfo siInfo; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 36
	}

	public T Min
	{
		 get { } //Length: 16
	}

	internal virtual T MinInternal
	{
		 get { } //Length: 40
	}

	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 116
	}

	public SortedSet`1() { }

	public SortedSet`1(IComparer<T> comparer) { }

	protected SortedSet`1(SerializationInfo info, StreamingContext context) { }

	public bool Add(T item) { }

	internal virtual bool AddIfNotPresent(T item) { }

	public virtual void Clear() { }

	public virtual bool Contains(T item) { }

	public void CopyTo(T[] array, int index, int count) { }

	public void CopyTo(T[] array, int index) { }

	internal virtual bool DoRemove(T item) { }

	internal virtual Node<T> FindNode(T item) { }

	public int get_Count() { }

	public T get_Min() { }

	internal virtual T get_MinInternal() { }

	public Enumerator<T> GetEnumerator() { }

	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action) { }

	private void InsertionBalance(Node<T> current, ref Node<T> parent, Node<T> grandParent, Node<T> greatGrandParent) { }

	internal virtual bool IsWithinRange(T item) { }

	private static int Log2(int value) { }

	protected virtual void OnDeserialization(object sender) { }

	public bool Remove(T item) { }

	private void ReplaceChildOrRoot(Node<T> parent, Node<T> child, Node<T> newChild) { }

	private void ReplaceNode(Node<T> match, Node<T> parentOfMatch, Node<T> successor, Node<T> parentOfSuccessor) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal void UpdateVersion() { }

	internal virtual void VersionCheck() { }

}

