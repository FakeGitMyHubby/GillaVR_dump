namespace System.ComponentModel;

public abstract class PropertyDescriptor : MemberDescriptor
{
	private TypeConverter _converter; //Field offset: 0x60
	private Hashtable _valueChangedHandlers; //Field offset: 0x68
	private object[] _editors; //Field offset: 0x70
	private Type[] _editorTypes; //Field offset: 0x78
	private int _editorCount; //Field offset: 0x80

	public abstract Type ComponentType
	{
		 get { } //Length: 0
	}

	public virtual TypeConverter Converter
	{
		 get { } //Length: 620
	}

	public virtual bool IsLocalizable
	{
		 get { } //Length: 224
	}

	public abstract bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public abstract Type PropertyType
	{
		 get { } //Length: 0
	}

	public DesignerSerializationVisibility SerializationVisibility
	{
		 get { } //Length: 204
	}

	public virtual bool SupportsChangeEvents
	{
		 get { } //Length: 8
	}

	protected PropertyDescriptor(string name, Attribute[] attrs) { }

	protected PropertyDescriptor(MemberDescriptor descr) { }

	protected PropertyDescriptor(MemberDescriptor descr, Attribute[] attrs) { }

	public virtual void AddValueChanged(object component, EventHandler handler) { }

	public abstract bool CanResetValue(object component) { }

	protected object CreateInstance(Type type) { }

	public override bool Equals(object obj) { }

	protected override void FillAttributes(IList attributeList) { }

	public abstract Type get_ComponentType() { }

	public virtual TypeConverter get_Converter() { }

	public virtual bool get_IsLocalizable() { }

	public abstract bool get_IsReadOnly() { }

	public abstract Type get_PropertyType() { }

	public DesignerSerializationVisibility get_SerializationVisibility() { }

	public virtual bool get_SupportsChangeEvents() { }

	public PropertyDescriptorCollection GetChildProperties(Attribute[] filter) { }

	public PropertyDescriptorCollection GetChildProperties(object instance) { }

	public virtual PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter) { }

	public PropertyDescriptorCollection GetChildProperties() { }

	public virtual object GetEditor(Type editorBaseType) { }

	public override int GetHashCode() { }

	protected override object GetInvocationTarget(Type type, object instance) { }

	protected Type GetTypeFromName(string typeName) { }

	public abstract object GetValue(object component) { }

	protected internal EventHandler GetValueChangedHandler(object component) { }

	protected virtual void OnValueChanged(object component, EventArgs e) { }

	public virtual void RemoveValueChanged(object component, EventHandler handler) { }

	public abstract void ResetValue(object component) { }

	public abstract void SetValue(object component, object value) { }

	public abstract bool ShouldSerializeValue(object component) { }

}

