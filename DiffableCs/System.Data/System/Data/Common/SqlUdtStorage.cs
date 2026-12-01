namespace System.Data.Common;

internal sealed class SqlUdtStorage : DataStorage
{
	private class TempAssemblyComparer : LinkedList<SimulationItem>
	{
		internal static readonly IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>> s_default; //Field offset: 0x0

		private static TempAssemblyComparer() { }

		private TempAssemblyComparer() { }

		public bool Equals(KeyValuePair<Type, XmlRootAttribute> x, KeyValuePair<Type, XmlRootAttribute> y) { }

		public int GetHashCode(KeyValuePair<Type, XmlRootAttribute> obj) { }

	}

	private static readonly ConcurrentDictionary<Type, object> s_typeToNull; //Field offset: 0x0
	private object[] _values; //Field offset: 0x50
	private readonly bool _implementsIXmlSerializable; //Field offset: 0x58
	private readonly bool _implementsIComparable; //Field offset: 0x59

	private static SqlUdtStorage() { }

	public SqlUdtStorage(DataColumn column, Type type) { }

	private SqlUdtStorage(DataColumn column, Type type, object nullValue) { }

	public override object Aggregate(int[] records, AggregateType kind) { }

	public override int Compare(int recordNo1, int recordNo2) { }

	public override int CompareValueTo(int recordNo1, object value) { }

	public override string ConvertObjectToXml(object value) { }

	public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	public override object ConvertXmlToObject(string s) { }

	public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	public override void Copy(int recordNo1, int recordNo2) { }

	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	public override object Get(int recordNo) { }

	protected override object GetEmptyStorage(int recordCount) { }

	internal static object GetStaticNullForUdtType(Type type) { }

	public override bool IsNull(int record) { }

	public override void Set(int recordNo, object value) { }

	public override void SetCapacity(int capacity) { }

	protected override void SetStorage(object store, BitArray nullbits) { }

}

