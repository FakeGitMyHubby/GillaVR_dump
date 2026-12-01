namespace Newtonsoft.Json.Utilities;

internal static class ReflectionUtils
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ConstructorInfo, bool> <>9__11_0; //Field offset: 0x8
		public static Func<MemberInfo, string> <>9__31_0; //Field offset: 0x10
		public static Func<ParameterInfo, Type> <>9__39_0; //Field offset: 0x18
		public static Func<FieldInfo, bool> <>9__41_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <GetChildPrivateFields>b__41_0(FieldInfo f) { }

		internal bool <GetDefaultConstructor>b__11_0(ConstructorInfo c) { }

		internal string <GetFieldsAndProperties>b__31_0(MemberInfo m) { }

		internal Type <GetMemberInfoFromType>b__39_0(ParameterInfo p) { }

	}

	private sealed class <>c__DisplayClass11_2
	{
		public MethodCall<object, object> call; //Field offset: 0x10

		public <>c__DisplayClass11_2() { }

		internal void <Create>b__2(object target, object arg) { }

	}

	private sealed class <>c__DisplayClass31_0
	{
		public MemberInfo memberInfo; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal bool <GetFieldsAndProperties>b__1(MemberInfo m) { }

	}

	private sealed class <>c__DisplayClass44_0
	{
		public PropertyInfo subTypeProperty; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal bool <GetChildPrivateProperties>b__0(PropertyInfo p) { }

		internal bool <GetChildPrivateProperties>b__1(PropertyInfo p) { }

	}

	private sealed class <>c__DisplayClass44_1
	{
		public Type subTypePropertyDeclaringType; //Field offset: 0x10
		public <>c__DisplayClass44_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass44_1() { }

		internal bool <GetChildPrivateProperties>b__2(PropertyInfo p) { }

	}

	public static readonly Type[] EmptyTypes; //Field offset: 0x0

	private static ReflectionUtils() { }

	public static bool CanReadMemberValue(MemberInfo member, bool nonPublic) { }

	public static bool CanSetMemberValue(MemberInfo member, bool nonPublic, bool canSetReadOnly) { }

	public static Type EnsureNotByRefType(Type t) { }

	public static Type EnsureNotNullableType(Type t) { }

	private static Nullable<int> GetAssemblyDelimiterIndex(string fullyQualifiedTypeName) { }

	public static T GetAttribute(object attributeProvider, bool inherit) { }

	public static T GetAttribute(object attributeProvider) { }

	public static Attribute[] GetAttributes(object attributeProvider, Type attributeType, bool inherit) { }

	public static T[] GetAttributes(object attributeProvider, bool inherit) { }

	public static MethodInfo GetBaseDefinition(PropertyInfo propertyInfo) { }

	private static void GetChildPrivateFields(IList<MemberInfo> initialFields, Type type, BindingFlags bindingAttr) { }

	private static void GetChildPrivateProperties(IList<PropertyInfo> initialProperties, Type type, BindingFlags bindingAttr) { }

	public static Type GetCollectionItemType(Type type) { }

	public static ConstructorInfo GetDefaultConstructor(Type t) { }

	public static ConstructorInfo GetDefaultConstructor(Type t, bool nonPublic) { }

	public static object GetDefaultValue(Type type) { }

	public static void GetDictionaryKeyValueTypes(Type dictionaryType, out Type keyType, out Type valueType) { }

	public static IEnumerable<FieldInfo> GetFields(Type targetType, BindingFlags bindingAttr) { }

	public static List<MemberInfo> GetFieldsAndProperties(Type type, BindingFlags bindingAttr) { }

	private static string GetFullyQualifiedTypeName(Type t, ISerializationBinder binder) { }

	public static MemberInfo GetMemberInfoFromType(Type targetType, MemberInfo memberInfo) { }

	public static Type GetMemberUnderlyingType(MemberInfo member) { }

	public static object GetMemberValue(MemberInfo member, object target) { }

	public static Type GetObjectType(object v) { }

	public static IEnumerable<PropertyInfo> GetProperties(Type targetType, BindingFlags bindingAttr) { }

	public static string GetTypeName(Type t, TypeNameAssemblyFormatHandling assemblyFormat, ISerializationBinder binder) { }

	public static bool HasDefaultConstructor(Type t, bool nonPublic) { }

	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition) { }

	public static bool ImplementsGenericDefinition(Type type, Type genericInterfaceDefinition, out Type implementingType) { }

	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition, out Type implementingType) { }

	public static bool InheritsGenericDefinition(Type type, Type genericClassDefinition) { }

	private static bool InheritsGenericDefinitionInternal(Type type, Type genericClassDefinition, out Type implementingType) { }

	public static bool IsByRefLikeType(Type type) { }

	public static bool IsGenericDefinition(Type type, Type genericInterfaceDefinition) { }

	public static bool IsIndexedProperty(PropertyInfo property) { }

	public static bool IsMethodOverridden(Type currentType, Type methodDeclaringType, string method) { }

	public static bool IsNullable(Type t) { }

	public static bool IsNullableType(Type t) { }

	private static bool IsOverridenGenericMember(MemberInfo memberInfo, BindingFlags bindingAttr) { }

	public static bool IsPublic(PropertyInfo property) { }

	public static bool IsVirtual(PropertyInfo propertyInfo) { }

	private static string RemoveAssemblyDetails(string fullyQualifiedTypeName) { }

	public static BindingFlags RemoveFlag(BindingFlags bindingAttr, BindingFlags flag) { }

	public static void SetMemberValue(MemberInfo member, object target, object value) { }

	public static StructMultiKey<string, string> SplitFullyQualifiedTypeName(string fullyQualifiedTypeName) { }

}

