namespace UnityEngine.UIElements;

internal struct CountingBloomFilter
{
	private sealed class <>c
	{
		public static readonly <>c<TContainer> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SetValueVisitor<TContainer> <.cctor>b__9_0() { }

		internal void <.cctor>b__9_1(SetValueVisitor<TContainer> v) { }

	}

	private <m_Counters>e__FixedBuffer m_Counters; //Field offset: 0x0

	private void AdjustSlot(uint index, bool increment) { }

	public bool ContainsHash(uint hash) { }

	private uint Hash1(uint hash) { }

	private uint Hash2(uint hash) { }

	public void InsertHash(uint hash) { }

	private bool IsSlotEmpty(uint index) { }

	public void RemoveHash(uint hash) { }

}

