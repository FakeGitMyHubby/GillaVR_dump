namespace UnityEngine.InputSystem.Utilities;

[DefaultMember("Item")]
internal struct InlinedArray`1 : Action<TEvent>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_1`1
	{
		public TValue secondValue; //Field offset: 0x0
		public <>c__DisplayClass34_0<TValue> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass34_1`1() { }

		internal bool <Merge>b__0(TValue x) { }

	}

	public int length; //Field offset: 0x0
	public TValue firstValue; //Field offset: 0x0
	public TValue[] additionalValues; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 28
	}

	public TValue Item
	{
		 get { } //Length: 156
		 set { } //Length: 152
	}

	public InlinedArray`1(TValue value) { }

	public InlinedArray`1(TValue firstValue, TValue[] additionalValues) { }

	public InlinedArray`1(IEnumerable<TValue> values) { }

	public void Append(IEnumerable<TValue> values) { }

	public int Append(TValue value) { }

	public int AppendWithCapacity(TValue value, int capacityIncrement = null) { }

	public void AssignWithCapacity(InlinedArray<TValue> values) { }

	public void Clear() { }

	public void ClearWithCapacity() { }

	public InlinedArray<TValue> Clone() { }

	public bool Contains(TValue value, IEqualityComparer<TValue> comparer) { }

	public int get_Capacity() { }

	public TValue get_Item(int index) { }

	public IEnumerator<TValue> GetEnumerator() { }

	public int IndexOf(TValue value) { }

	public void Merge(InlinedArray<TValue> other) { }

	public void Remove(TValue value) { }

	public void RemoveAt(int index) { }

	public void RemoveAtByMovingTailWithCapacity(int index) { }

	public void RemoveAtWithCapacity(int index) { }

	public bool RemoveByMovingTailWithCapacity(TValue value) { }

	public void set_Item(int index, TValue value) { }

	public void SetLength(int size) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TValue[] ToArray() { }

	public TOther[] ToArray(Func<TValue, TOther> mapFunction) { }

}

