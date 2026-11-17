namespace System.Xml.Schema;

[DefaultMember("Item")]
public class XmlSchemaObjectTable
{
	internal enum EnumeratorType : int
	{
		Keys = null,
		Values = null,
		DictionaryEntry = null,
	}

	private class NamespacePrefixForQName : T
	{
		public string prefix; //Field offset: 0x10
		public string ns; //Field offset: 0x18

		public NamespacePrefixForQName(string prefix, string ns) { }

		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

		public string LookupNamespace(string prefix) { }

		public string LookupPrefix(string namespaceName) { }

	}

	internal class ValuesCollection : Action<DeleteStatisticsResponse>, T
	{
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		private int size; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsSynchronized
		{
			 get { } //Length: 164
		}

		public object SyncRoot
		{
			 get { } //Length: 164
		}

		internal ValuesCollection(List<XmlSchemaObjectEntry> entries, int size) { }

		public void CopyTo(Array array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsSynchronized() { }

		public object get_SyncRoot() { }

		public IEnumerator GetEnumerator() { }

	}

	internal struct XmlSchemaObjectEntry
	{
		internal XmlQualifiedName qname; //Field offset: 0x0
		internal XmlSchemaObject xso; //Field offset: 0x8

		public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value) { }

	}

	internal class XSOEnumerator : Action<DeleteSteamResponse>
	{
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		private EnumeratorType enumType; //Field offset: 0x18
		protected int currentIndex; //Field offset: 0x1C
		protected int size; //Field offset: 0x20
		protected XmlQualifiedName currentKey; //Field offset: 0x28
		protected XmlSchemaObject currentValue; //Field offset: 0x30

		public object Current
		{
			 get { } //Length: 432
		}

		internal XSOEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private Dictionary<XmlQualifiedName, XmlSchemaObject> table; //Field offset: 0x10
	private List<XmlSchemaObjectEntry> entries; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 80
	}

	public XmlSchemaObject Item
	{
		 get { } //Length: 120
	}

	public ICollection Values
	{
		 get { } //Length: 160
	}

	internal XmlSchemaObjectTable() { }

	internal void Add(XmlQualifiedName name, XmlSchemaObject value) { }

	internal void Clear() { }

	public bool Contains(XmlQualifiedName name) { }

	private int FindIndexByValue(XmlSchemaObject xso) { }

	public int get_Count() { }

	public XmlSchemaObject get_Item(XmlQualifiedName name) { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	internal void Insert(XmlQualifiedName name, XmlSchemaObject value) { }

	internal void Remove(XmlQualifiedName name) { }

	internal void Replace(XmlQualifiedName name, XmlSchemaObject value) { }

}

