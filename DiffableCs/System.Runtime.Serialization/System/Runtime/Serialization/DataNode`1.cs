namespace System.Runtime.Serialization;

internal class DataNode`1 : List<MarkToMarkAdjustmentRecord>
{
	protected Type dataType; //Field offset: 0x0
	private K value; //Field offset: 0x0
	private string dataContractName; //Field offset: 0x0
	private string dataContractNamespace; //Field offset: 0x0
	private string clrTypeName; //Field offset: 0x0
	private string clrAssemblyName; //Field offset: 0x0
	private string id; //Field offset: 0x0
	private bool isFinalValue; //Field offset: 0x0

	public string ClrAssemblyName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ClrTypeName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DataContractName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DataContractNamespace
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type DataType
	{
		 get { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool PreservesReferences
	{
		 get { } //Length: 104
	}

	private bool System.Runtime.Serialization.IDataNode.IsFinalValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object Value
	{
		 get { } //Length: 40
		 set { } //Length: 108
	}

	internal DataNode`1() { }

	internal DataNode`1(K value) { }

	internal void AddQualifiedNameAttribute(ElementData element, string elementPrefix, string elementName, string elementNs, string valueName, string valueNs) { }

	public virtual void Clear() { }

	public string get_ClrAssemblyName() { }

	public string get_ClrTypeName() { }

	public string get_DataContractName() { }

	public string get_DataContractNamespace() { }

	public Type get_DataType() { }

	public string get_Id() { }

	public bool get_PreservesReferences() { }

	public object get_Value() { }

	public virtual void GetData(ElementData element) { }

	public K GetValue() { }

	public void set_ClrAssemblyName(string value) { }

	public void set_ClrTypeName(string value) { }

	public void set_DataContractName(string value) { }

	public void set_DataContractNamespace(string value) { }

	public void set_Id(string value) { }

	public void set_Value(object value) { }

	private bool System.Runtime.Serialization.IDataNode.get_IsFinalValue() { }

	private void System.Runtime.Serialization.IDataNode.set_IsFinalValue(bool value) { }

}

