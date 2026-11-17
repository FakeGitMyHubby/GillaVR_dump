namespace System.ComponentModel;

internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor
{
	private readonly ReflectPropertyDescriptor _extenderInfo; //Field offset: 0x88
	private readonly IExtenderProvider _provider; //Field offset: 0x90

	public override Type ComponentType
	{
		 get { } //Length: 32
	}

	public override string DisplayName
	{
		 get { } //Length: 464
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 228
	}

	public override Type PropertyType
	{
		 get { } //Length: 32
	}

	public ExtendedPropertyDescriptor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes) { }

	public ExtendedPropertyDescriptor(PropertyDescriptor extender, Attribute[] attributes) { }

	public override bool CanResetValue(object comp) { }

	public override Type get_ComponentType() { }

	public override string get_DisplayName() { }

	public override bool get_IsReadOnly() { }

	public override Type get_PropertyType() { }

	public override object GetValue(object comp) { }

	public override void ResetValue(object comp) { }

	public override void SetValue(object component, object value) { }

	public override bool ShouldSerializeValue(object comp) { }

}

