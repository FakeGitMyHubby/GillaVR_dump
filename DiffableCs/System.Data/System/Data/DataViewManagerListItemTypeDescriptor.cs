namespace System.Data;

internal sealed class DataViewManagerListItemTypeDescriptor : Fixed2<float>
{
	private DataViewManager _dataViewManager; //Field offset: 0x10
	private PropertyDescriptorCollection _propsCollection; //Field offset: 0x18

	internal DataViewManagerListItemTypeDescriptor(DataViewManager dataViewManager) { }

	internal DataView GetDataView(DataTable table) { }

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

}

