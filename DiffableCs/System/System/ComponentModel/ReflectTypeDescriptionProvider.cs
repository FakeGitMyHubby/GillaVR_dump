namespace System.ComponentModel;

internal sealed class ReflectTypeDescriptionProvider : TypeDescriptionProvider
{
	private class Site : IEquatable<T>, T
	{
		private IComponent component; //Field offset: 0x10
		private Container container; //Field offset: 0x18
		private string name; //Field offset: 0x20

		public IComponent Component
		{
			 get { } //Length: 8
		}

		public IContainer Container
		{
			 get { } //Length: 8
		}

		public bool DesignMode
		{
			 get { } //Length: 8
		}

		public string Name
		{
			 get { } //Length: 8
			 set { } //Length: 116
		}

		internal Site(IComponent component, Container container, string name) { }

		public IComponent get_Component() { }

		public IContainer get_Container() { }

		public bool get_DesignMode() { }

		public string get_Name() { }

		public object GetService(Type service) { }

		public void set_Name(string value) { }

	}

	private static Type[] _typeConstructor; //Field offset: 0x0
	private static Hashtable _editorTables; //Field offset: 0x8
	private static Hashtable _intrinsicTypeConverters; //Field offset: 0x10
	private static object _intrinsicReferenceKey; //Field offset: 0x18
	private static object _intrinsicNullableKey; //Field offset: 0x20
	private static object _dictionaryKey; //Field offset: 0x28
	private static Hashtable _propertyCache; //Field offset: 0x30
	private static Hashtable _eventCache; //Field offset: 0x38
	private static Hashtable _attributeCache; //Field offset: 0x40
	private static Hashtable _extendedPropertyCache; //Field offset: 0x48
	private static readonly Guid _extenderProviderKey; //Field offset: 0x50
	private static readonly Guid _extenderPropertiesKey; //Field offset: 0x60
	private static readonly Guid _extenderProviderPropertiesKey; //Field offset: 0x70
	private static readonly Type[] _skipInterfaceAttributeList; //Field offset: 0x80
	private static object _internalSyncObject; //Field offset: 0x88
	private Hashtable _typeData; //Field offset: 0x20

	internal static Guid ExtenderProviderKey
	{
		 get { } //Length: 88
	}

	private static Hashtable IntrinsicTypeConverters
	{
		 get { } //Length: 2504
	}

	private static ReflectTypeDescriptionProvider() { }

	internal ReflectTypeDescriptionProvider() { }

	internal static void AddEditorTable(Type editorBaseType, Hashtable table) { }

	private static object CreateInstance(Type objectType, Type callingType) { }

	public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args) { }

	internal static Guid get_ExtenderProviderKey() { }

	private static Hashtable get_IntrinsicTypeConverters() { }

	internal AttributeCollection GetAttributes(Type type) { }

	public override IDictionary GetCache(object instance) { }

	internal string GetClassName(Type type) { }

	internal string GetComponentName(Type type, object instance) { }

	internal TypeConverter GetConverter(Type type, object instance) { }

	internal EventDescriptor GetDefaultEvent(Type type, object instance) { }

	internal PropertyDescriptor GetDefaultProperty(Type type, object instance) { }

	internal object GetEditor(Type type, object instance, Type editorBaseType) { }

	private static Hashtable GetEditorTable(Type editorBaseType) { }

	internal EventDescriptorCollection GetEvents(Type type) { }

	internal AttributeCollection GetExtendedAttributes(object instance) { }

	internal string GetExtendedClassName(object instance) { }

	internal string GetExtendedComponentName(object instance) { }

	internal TypeConverter GetExtendedConverter(object instance) { }

	internal EventDescriptor GetExtendedDefaultEvent(object instance) { }

	internal PropertyDescriptor GetExtendedDefaultProperty(object instance) { }

	internal object GetExtendedEditor(object instance, Type editorBaseType) { }

	internal EventDescriptorCollection GetExtendedEvents(object instance) { }

	internal PropertyDescriptorCollection GetExtendedProperties(object instance) { }

	internal object GetExtendedPropertyOwner(object instance, PropertyDescriptor pd) { }

	public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	protected internal override IExtenderProvider[] GetExtenderProviders(object instance) { }

	private static IExtenderProvider[] GetExtenders(ICollection components, object instance, IDictionary cache) { }

	public override string GetFullComponentName(object component) { }

	internal Type[] GetPopulatedTypes(Module module) { }

	internal PropertyDescriptorCollection GetProperties(Type type) { }

	internal object GetPropertyOwner(Type type, object instance, PropertyDescriptor pd) { }

	public override Type GetReflectionType(Type objectType, object instance) { }

	private ReflectedTypeData GetTypeData(Type type, bool createIfNeeded) { }

	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	private static Type GetTypeFromName(string typeName) { }

	internal bool IsPopulated(Type type) { }

	private static Attribute[] ReflectGetAttributes(Type type) { }

	internal static Attribute[] ReflectGetAttributes(MemberInfo member) { }

	private static EventDescriptor[] ReflectGetEvents(Type type) { }

	private static PropertyDescriptor[] ReflectGetExtendedProperties(IExtenderProvider provider) { }

	private static PropertyDescriptor[] ReflectGetProperties(Type type) { }

	internal void Refresh(Type type) { }

	private static object SearchIntrinsicTable(Hashtable table, Type callingType) { }

}

