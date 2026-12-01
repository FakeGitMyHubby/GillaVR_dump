namespace UnityEngine.InputSystem.Utilities;

internal struct InlinedArray`1 : T, IList<IDataNode>
{
	private sealed class <>c__DisplayClass34_1`1
	{
		public TValue secondValue; //Field offset: 0x0
		public <>c__DisplayClass34_0<TValue> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass34_1`1() { }

		internal bool <Merge>b__0(TValue x) { }

	}

	public int length; //Field offset: 0x0
	public TOther firstValue; //Field offset: 0x0
	public TOther[] additionalValues; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 28
	}

	public TOther Item
	{
		 get { } //Length: 156
		 set { } //Length: 152
	}

	public InlinedArray`1(TOther value) { }

	public InlinedArray`1(TOther firstValue, TOther[] additionalValues) { }

	public InlinedArray`1(IEnumerable<TOther> values) { }

	public void Append(IEnumerable<TOther> values) { }

	public int Append(TOther value) { }

	public int AppendWithCapacity(TOther value, int capacityIncrement = null) { }

	public void AssignWithCapacity(InlinedArray<TOther> values) { }

	public void Clear() { }

	public void ClearWithCapacity() { }

	public InlinedArray<TOther> Clone() { }

	public bool Contains(TOther value, IEqualityComparer<TOther> comparer) { }

	public int get_Capacity() { }

	public TOther get_Item(int index) { }

	public IEnumerator<TOther> GetEnumerator() { }

	public int IndexOf(TOther value) { }

	public void Merge(InlinedArray<TOther> other) { }

	public void Remove(TOther value) { }

	public void RemoveAt(int index) { }

	public void RemoveAtByMovingTailWithCapacity(int index) { }

	public void RemoveAtWithCapacity(int index) { }

	public bool RemoveByMovingTailWithCapacity(TOther value) { }

	public void set_Item(int index, TOther value) { }

	public void SetLength(int size) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TOther[] ToArray() { }

	public TValue[] ToArray(Func<TOther, TValue> mapFunction) { }

}

