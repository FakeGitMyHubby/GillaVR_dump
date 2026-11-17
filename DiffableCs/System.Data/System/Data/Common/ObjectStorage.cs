namespace System.Data.Common;

internal sealed class ObjectStorage : DataStorage
{
	private enum Families : int
	{
		DATETIME = null,
		NUMBER = null,
		STRING = null,
		BOOLEAN = null,
		ARRAY = null,
	}

	private sealed class TableSchemaInfo
	{
		public DataTable TableSchema; //Field offset: 0x10
		public XmlNodeIdHashtable ColumnsSchemaMap; //Field offset: 0x18

		public TableSchemaInfo(DataTable tableSchema) { }

	}

	private static readonly object s_defaultValue; //Field offset: 0x0
	private static readonly object s_tempAssemblyCacheLock; //Field offset: 0x8
	private static Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> s_tempAssemblyCache; //Field offset: 0x10
	private static readonly XmlSerializerFactory s_serializerFactory; //Field offset: 0x18
	private object[] _values; //Field offset: 0x50
	private readonly bool _implementsIXmlSerializable; //Field offset: 0x58

	private static ObjectStorage() { }

	internal ObjectStorage(DataColumn column, Type type) { }

	public override object Aggregate(int[] records, AggregateType kind) { }

	public override int Compare(int recordNo1, int recordNo2) { }

	private int CompareTo(object valueNo1, object valueNo2) { }

	public override int CompareValueTo(int recordNo1, object value) { }

	private int CompareWithFamilies(object valueNo1, object valueNo2) { }

	public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	public override string ConvertObjectToXml(object value) { }

	public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	public override object ConvertXmlToObject(string s) { }

	public override void Copy(int recordNo1, int recordNo2) { }

	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	public override object Get(int recordNo) { }

	protected override object GetEmptyStorage(int recordCount) { }

	private Families GetFamily(Type dataType) { }

	internal static XmlSerializer GetXmlSerializer(Type type, XmlRootAttribute attribute) { }

	internal static XmlSerializer GetXmlSerializer(Type type) { }

	public override bool IsNull(int record) { }

	public override void Set(int recordNo, object value) { }

	public override void SetCapacity(int capacity) { }

	protected override void SetStorage(object store, BitArray nullbits) { }

	internal static void VerifyIDynamicMetaObjectProvider(Type type) { }

}

