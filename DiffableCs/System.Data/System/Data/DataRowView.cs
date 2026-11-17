namespace System.Data;

[DefaultMember("Item")]
public class DataRowView : Entry<ValueTuple<__Il2CppInt32Enum, int>, __Canon>, T, Entry<ValueTuple<__Canon, int, int>, __Canon>, T
{
	private static readonly PropertyDescriptorCollection s_zeroPropertyDescriptorCollection; //Field offset: 0x0
	private readonly DataView _dataView; //Field offset: 0x10
	private readonly DataRow _row; //Field offset: 0x18
	private bool _delayBeginEdit; //Field offset: 0x20
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x28

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public DataView DataView
	{
		 get { } //Length: 8
	}

	public bool IsNew
	{
		 get { } //Length: 36
	}

	public DataRow Row
	{
		 get { } //Length: 8
	}

	private DataRowVersion RowVersionDefault
	{
		 get { } //Length: 88
	}

	private string System.ComponentModel.IDataErrorInfo.Error
	{
		 get { } //Length: 56
	}

	private string System.ComponentModel.IDataErrorInfo.Item
	{
		 get { } //Length: 40
	}

	private static DataRowView() { }

	internal DataRowView(DataView dataView, DataRow row) { }

	[CompilerGenerated]
	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void BeginEdit() { }

	public void CancelEdit() { }

	public DataView CreateChildView(DataRelation relation) { }

	public DataView CreateChildView(DataRelation relation, bool followParent) { }

	public void EndEdit() { }

	public override bool Equals(object other) { }

	public DataView get_DataView() { }

	public bool get_IsNew() { }

	public DataRow get_Row() { }

	private DataRowVersion get_RowVersionDefault() { }

	internal object GetColumnValue(DataColumn column) { }

	public override int GetHashCode() { }

	internal int GetRecord() { }

	internal bool HasRecord() { }

	internal void RaisePropertyChangedEvent(string propName) { }

	[CompilerGenerated]
	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	internal void SetColumnValue(DataColumn column, object value) { }

	private AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	private string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

	private string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

	private TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	private EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

	private PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

	private object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	private object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	private string System.ComponentModel.IDataErrorInfo.get_Error() { }

	private string System.ComponentModel.IDataErrorInfo.get_Item(string colName) { }

}

