namespace System.Xml;

public class XmlBinaryWriterSession
{
	private struct Entry
	{
		public TArgument Key; //Field offset: 0x0
		public TArray Value; //Field offset: 0x0
		public int Time; //Field offset: 0x0

	}

	private class PriorityDictionary`2
	{
		private struct AttributeValue
		{
			private string captureText; //Field offset: 0x0
			private XmlDictionaryString captureXText; //Field offset: 0x8
			private MemoryStream captureStream; //Field offset: 0x10

			public void Clear() { }

			public void WriteBase64Text(byte[] trailBytes, int trailByteCount, byte[] buffer, int offset, int count) { }

			public void WriteText(string s) { }

			public void WriteText(XmlDictionaryString s) { }

			public void WriteTo(XmlBinaryNodeWriter writer) { }

		}

		private Dictionary<K, V> dictionary; //Field offset: 0x0
		private Entry<K, V>[] list; //Field offset: 0x0
		private int listCount; //Field offset: 0x0
		private int now; //Field offset: 0x0

		private int Now
		{
			 get { } //Length: 52
		}

		public void Add(K key, V value) { }

		private void DecreaseAll() { }

		private int get_Now() { }

		public bool TryGetValue(K key, out V value) { }

	}

	private PriorityDictionary<string, int> strings; //Field offset: 0x10
	private PriorityDictionary<IXmlDictionary, IntArray> maps; //Field offset: 0x18
	private int nextKey; //Field offset: 0x20

	private int Add(string s) { }

	private IntArray AddKeys(IXmlDictionary dictionary, int minCount) { }

	public virtual bool TryAdd(XmlDictionaryString value, out int key) { }

	internal bool TryLookup(XmlDictionaryString s, out int key) { }

}

