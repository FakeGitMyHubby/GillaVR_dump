namespace System.ComponentModel;

public abstract class CustomTypeDescriptor : IEqualityComparer<PlayerRef>
{
	private readonly ICustomTypeDescriptor _parent; //Field offset: 0x10

	protected CustomTypeDescriptor() { }

	protected CustomTypeDescriptor(ICustomTypeDescriptor parent) { }

	public virtual AttributeCollection GetAttributes() { }

	public virtual string GetClassName() { }

	public virtual string GetComponentName() { }

	public virtual TypeConverter GetConverter() { }

	public virtual EventDescriptor GetDefaultEvent() { }

	public virtual PropertyDescriptor GetDefaultProperty() { }

	public virtual object GetEditor(Type editorBaseType) { }

	public virtual EventDescriptorCollection GetEvents() { }

	public virtual EventDescriptorCollection GetEvents(Attribute[] attributes) { }

	public virtual PropertyDescriptorCollection GetProperties() { }

	public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes) { }

	public virtual object GetPropertyOwner(PropertyDescriptor pd) { }

}

