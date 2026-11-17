namespace System.ComponentModel;

internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
{
	private readonly Type _type; //Field offset: 0x20

	internal TypeDescriptionProvider Provider
	{
		 get { } //Length: 92
	}

	internal DelegatingTypeDescriptionProvider(Type type) { }

	public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	internal TypeDescriptionProvider get_Provider() { }

	public override IDictionary GetCache(object instance) { }

	public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	protected internal override IExtenderProvider[] GetExtenderProviders(object instance) { }

	public override string GetFullComponentName(object component) { }

	public override Type GetReflectionType(Type objectType, object instance) { }

	public override Type GetRuntimeType(Type objectType) { }

	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	public override bool IsSupportedType(Type type) { }

}

