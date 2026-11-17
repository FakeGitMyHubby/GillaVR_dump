namespace UnityEngine.UIElements.UIR;

internal class EntryPool
{
	public struct Alloc2D
	{
		public RectInt rect; //Field offset: 0x0
		public Row row; //Field offset: 0x10
		public Alloc alloc; //Field offset: 0x18

		public Alloc2D(Row row, Alloc alloc, int width, int height) { }

	}

	private static readonly Func<Entry> k_CreateAction; //Field offset: 0x0
	private static readonly Action<Entry> k_ResetAction; //Field offset: 0x8
	private Stack<Entry>[] m_ThreadEntries; //Field offset: 0x10
	private ImplicitPool<Entry> m_SharedPool; //Field offset: 0x18

	private static EntryPool() { }

	public EntryPool(int maxCapacity = null) { }

	public Entry Get() { }

	public void ReturnAll() { }

}

