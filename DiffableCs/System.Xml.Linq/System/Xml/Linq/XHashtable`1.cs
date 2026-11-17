namespace System.Xml.Linq;

internal sealed class XHashtable`1
{
	private struct Entry
	{
		public TValue Value; //Field offset: 0x0
		public int HashCode; //Field offset: 0x0
		public int Next; //Field offset: 0x0

	}

	public delegate ExtractKeyDelegate
	{

		public ExtractKeyDelegate(object object, nint method) { }

		public virtual string Invoke(TValue value) { }

	}

	private XHashtableState<TValue> _state; //Field offset: 0x0

	public XHashtable`1(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

	public TValue Add(TValue value) { }

	public bool TryGetValue(string key, int index, int count, out TValue value) { }

}

