namespace UnityEngine.Rendering;

public class ContextContainer : IEquatable<T>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__4_0(CommandBuffer x) { }

	}

	private static class TypeId`1
	{
		public static uint value; //Field offset: 0x0

		private static TypeId`1() { }

	}

	private static uint s_TypeCount; //Field offset: 0x0
	private Item[] m_Items; //Field offset: 0x10
	private List<uint> m_ActiveItemIndices; //Field offset: 0x18

	public ContextContainer() { }

	public bool Contains() { }

	private bool Contains(uint typeId) { }

	public CBType Create() { }

	private T CreateAndGetData(uint typeId) { }

	public void Dispose() { }

	public CBType Get() { }

	public T GetOrCreate() { }

}

