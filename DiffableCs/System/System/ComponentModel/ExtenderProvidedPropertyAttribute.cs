namespace System.ComponentModel;

public sealed class ExtenderProvidedPropertyAttribute : Attribute
{
	private PropertyDescriptor <ExtenderProperty>k__BackingField; //Field offset: 0x10
	private IExtenderProvider <Provider>k__BackingField; //Field offset: 0x18
	private Type <ReceiverType>k__BackingField; //Field offset: 0x20

	public PropertyDescriptor ExtenderProperty
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public IExtenderProvider Provider
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Type ReceiverType
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ExtenderProvidedPropertyAttribute() { }

	internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider) { }

	public override bool Equals(object obj) { }

	public PropertyDescriptor get_ExtenderProperty() { }

	public IExtenderProvider get_Provider() { }

	public Type get_ReceiverType() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	private void set_ExtenderProperty(PropertyDescriptor value) { }

	private void set_Provider(IExtenderProvider value) { }

	private void set_ReceiverType(Type value) { }

}

