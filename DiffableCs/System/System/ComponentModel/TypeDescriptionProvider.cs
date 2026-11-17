namespace System.ComponentModel;

public abstract class TypeDescriptionProvider
{
	private class ReferenceComparer : T
	{
		private ReferenceConverter _converter; //Field offset: 0x10

		public ReferenceComparer(ReferenceConverter converter) { }

		public int Compare(object item1, object item2) { }

	}

	private readonly TypeDescriptionProvider _parent; //Field offset: 0x10
	private EmptyCustomTypeDescriptor _emptyDescriptor; //Field offset: 0x18

	protected TypeDescriptionProvider() { }

	protected TypeDescriptionProvider(TypeDescriptionProvider parent) { }

	public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	public virtual IDictionary GetCache(object instance) { }

	public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	protected internal virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

	public virtual string GetFullComponentName(object component) { }

	public Type GetReflectionType(Type objectType) { }

	public Type GetReflectionType(object instance) { }

	public virtual Type GetReflectionType(Type objectType, object instance) { }

	public virtual Type GetRuntimeType(Type reflectionType) { }

	public ICustomTypeDescriptor GetTypeDescriptor(Type objectType) { }

	public ICustomTypeDescriptor GetTypeDescriptor(object instance) { }

	public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	public virtual bool IsSupportedType(Type type) { }

}

