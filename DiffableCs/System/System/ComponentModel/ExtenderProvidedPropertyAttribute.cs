namespace System.ComponentModel;

[AttributeUsage(32767)]
public sealed class ExtenderProvidedPropertyAttribute : Attribute
{
	[CompilerGenerated]
	private PropertyDescriptor <ExtenderProperty>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IExtenderProvider <Provider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <ReceiverType>k__BackingField; //Field offset: 0x20

	public PropertyDescriptor ExtenderProperty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IExtenderProvider Provider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Type ReceiverType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ExtenderProvidedPropertyAttribute() { }

	internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public PropertyDescriptor get_ExtenderProperty() { }

	[CompilerGenerated]
	public IExtenderProvider get_Provider() { }

	[CompilerGenerated]
	public Type get_ReceiverType() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	[CompilerGenerated]
	private void set_ExtenderProperty(PropertyDescriptor value) { }

	[CompilerGenerated]
	private void set_Provider(IExtenderProvider value) { }

	[CompilerGenerated]
	private void set_ReceiverType(Type value) { }

}

