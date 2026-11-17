namespace System.Data.Common;

internal sealed class BigIntegerStorage : DataStorage
{
	private BigInteger[] _values; //Field offset: 0x50

	internal BigIntegerStorage(DataColumn column) { }

	public override object Aggregate(int[] records, AggregateType kind) { }

	public override int Compare(int recordNo1, int recordNo2) { }

	public override int CompareValueTo(int recordNo, object value) { }

	internal static object ConvertFromBigInteger(BigInteger value, Type type, IFormatProvider formatProvider) { }

	public override string ConvertObjectToXml(object value) { }

	internal static BigInteger ConvertToBigInteger(object value, IFormatProvider formatProvider) { }

	public override object ConvertValue(object value) { }

	public override object ConvertXmlToObject(string s) { }

	public override void Copy(int recordNo1, int recordNo2) { }

	protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex) { }

	public override object Get(int record) { }

	protected override object GetEmptyStorage(int recordCount) { }

	public override void Set(int record, object value) { }

	public override void SetCapacity(int capacity) { }

	protected override void SetStorage(object store, BitArray nullbits) { }

}

