namespace System;

public abstract class Type : MemberInfo
{
	private static Binder s_defaultBinder; //Field offset: 0x0
	public static readonly char Delimiter; //Field offset: 0x8
	public static readonly Type[] EmptyTypes; //Field offset: 0x10
	public static readonly object Missing; //Field offset: 0x18
	public static readonly MemberFilter FilterAttribute; //Field offset: 0x20
	public static readonly MemberFilter FilterName; //Field offset: 0x28
	public static readonly MemberFilter FilterNameIgnoreCase; //Field offset: 0x30
	internal RuntimeTypeHandle _impl; //Field offset: 0x10

	public abstract Assembly Assembly
	{
		 get { } //Length: 0
	}

	public abstract string AssemblyQualifiedName
	{
		 get { } //Length: 0
	}

	public TypeAttributes Attributes
	{
		 get { } //Length: 16
	}

	public abstract Type BaseType
	{
		 get { } //Length: 0
	}

	public virtual bool ContainsGenericParameters
	{
		 get { } //Length: 256
	}

	public virtual MethodBase DeclaringMethod
	{
		 get { } //Length: 8
	}

	public override Type DeclaringType
	{
		 get { } //Length: 8
	}

	public static Binder DefaultBinder
	{
		 get { } //Length: 196
	}

	public abstract string FullName
	{
		 get { } //Length: 0
	}

	internal string FullNameOrDefault
	{
		 get { } //Length: 288
	}

	public virtual GenericParameterAttributes GenericParameterAttributes
	{
		 get { } //Length: 56
	}

	public virtual int GenericParameterPosition
	{
		 get { } //Length: 76
	}

	public virtual Type[] GenericTypeArguments
	{
		 get { } //Length: 196
	}

	public bool HasElementType
	{
		 get { } //Length: 16
	}

	internal string InternalNameIfAvailable
	{
		 get { } //Length: 32
	}

	public bool IsAbstract
	{
		 get { } //Length: 32
	}

	public bool IsArray
	{
		 get { } //Length: 16
	}

	public bool IsByRef
	{
		 get { } //Length: 16
	}

	public bool IsClass
	{
		 get { } //Length: 72
	}

	public virtual bool IsCollectible
	{
		 get { } //Length: 8
	}

	public bool IsCOMObject
	{
		 get { } //Length: 16
	}

	public virtual bool IsConstructedGenericType
	{
		 get { } //Length: 36
	}

	public bool IsContextful
	{
		 get { } //Length: 16
	}

	public virtual bool IsEnum
	{
		 get { } //Length: 84
	}

	public bool IsExplicitLayout
	{
		 get { } //Length: 40
	}

	public virtual bool IsGenericMethodParameter
	{
		 get { } //Length: 76
	}

	public virtual bool IsGenericParameter
	{
		 get { } //Length: 8
	}

	public virtual bool IsGenericType
	{
		 get { } //Length: 8
	}

	public virtual bool IsGenericTypeDefinition
	{
		 get { } //Length: 8
	}

	public bool IsInterface
	{
		 get { } //Length: 196
	}

	public bool IsMarshalByRef
	{
		 get { } //Length: 16
	}

	public bool IsNested
	{
		 get { } //Length: 64
	}

	public bool IsNestedAssembly
	{
		 get { } //Length: 40
	}

	public bool IsNestedPrivate
	{
		 get { } //Length: 40
	}

	public bool IsNestedPublic
	{
		 get { } //Length: 40
	}

	public bool IsNotPublic
	{
		 get { } //Length: 36
	}

	public bool IsPointer
	{
		 get { } //Length: 16
	}

	public bool IsPrimitive
	{
		 get { } //Length: 16
	}

	public bool IsPublic
	{
		 get { } //Length: 40
	}

	public bool IsSealed
	{
		 get { } //Length: 32
	}

	public virtual bool IsSerializable
	{
		 get { } //Length: 292
	}

	public virtual bool IsSignatureType
	{
		 get { } //Length: 8
	}

	internal virtual bool IsSzArray
	{
		 get { } //Length: 8
	}

	public virtual bool IsSZArray
	{
		 get { } //Length: 36
	}

	public bool IsValueType
	{
		 get { } //Length: 16
	}

	public virtual bool IsVariableBoundArray
	{
		 get { } //Length: 72
	}

	public bool IsVisible
	{
		 get { } //Length: 352
	}

	public override MemberTypes MemberType
	{
		 get { } //Length: 8
	}

	public abstract Module Module
	{
		 get { } //Length: 0
	}

	internal string NameOrDefault
	{
		 get { } //Length: 112
	}

	public abstract string Namespace
	{
		 get { } //Length: 0
	}

	public override Type ReflectedType
	{
		 get { } //Length: 8
	}

	public virtual RuntimeTypeHandle TypeHandle
	{
		 get { } //Length: 56
	}

	public abstract Type UnderlyingSystemType
	{
		 get { } //Length: 0
	}

	private static Type() { }

	protected Type() { }

	private static int BinarySearch(Array array, object value) { }

	public override bool Equals(object o) { }

	public virtual bool Equals(Type o) { }

	private static bool FilterAttributeImpl(MemberInfo m, object filterCriteria) { }

	private static bool FilterNameIgnoreCaseImpl(MemberInfo m, object filterCriteria) { }

	private static bool FilterNameImpl(MemberInfo m, object filterCriteria) { }

	internal string FormatTypeName() { }

	internal virtual string FormatTypeName(bool serialization) { }

	public abstract Assembly get_Assembly() { }

	public abstract string get_AssemblyQualifiedName() { }

	public TypeAttributes get_Attributes() { }

	public abstract Type get_BaseType() { }

	public virtual bool get_ContainsGenericParameters() { }

	public virtual MethodBase get_DeclaringMethod() { }

	public override Type get_DeclaringType() { }

	public static Binder get_DefaultBinder() { }

	public abstract string get_FullName() { }

	internal string get_FullNameOrDefault() { }

	public virtual GenericParameterAttributes get_GenericParameterAttributes() { }

	public virtual int get_GenericParameterPosition() { }

	public virtual Type[] get_GenericTypeArguments() { }

	public bool get_HasElementType() { }

	internal string get_InternalNameIfAvailable() { }

	public bool get_IsAbstract() { }

	public bool get_IsArray() { }

	public bool get_IsByRef() { }

	public bool get_IsClass() { }

	public virtual bool get_IsCollectible() { }

	public bool get_IsCOMObject() { }

	public virtual bool get_IsConstructedGenericType() { }

	public bool get_IsContextful() { }

	public virtual bool get_IsEnum() { }

	public bool get_IsExplicitLayout() { }

	public virtual bool get_IsGenericMethodParameter() { }

	public virtual bool get_IsGenericParameter() { }

	public virtual bool get_IsGenericType() { }

	public virtual bool get_IsGenericTypeDefinition() { }

	public bool get_IsInterface() { }

	public bool get_IsMarshalByRef() { }

	public bool get_IsNested() { }

	public bool get_IsNestedAssembly() { }

	public bool get_IsNestedPrivate() { }

	public bool get_IsNestedPublic() { }

	public bool get_IsNotPublic() { }

	public bool get_IsPointer() { }

	public bool get_IsPrimitive() { }

	public bool get_IsPublic() { }

	public bool get_IsSealed() { }

	public virtual bool get_IsSerializable() { }

	public virtual bool get_IsSignatureType() { }

	internal virtual bool get_IsSzArray() { }

	public virtual bool get_IsSZArray() { }

	public bool get_IsValueType() { }

	public virtual bool get_IsVariableBoundArray() { }

	public bool get_IsVisible() { }

	public override MemberTypes get_MemberType() { }

	public abstract Module get_Module() { }

	internal string get_NameOrDefault() { }

	public abstract string get_Namespace() { }

	public override Type get_ReflectedType() { }

	public virtual RuntimeTypeHandle get_TypeHandle() { }

	public abstract Type get_UnderlyingSystemType() { }

	public virtual int GetArrayRank() { }

	protected abstract TypeAttributes GetAttributeFlagsImpl() { }

	[ComVisible(True)]
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(True)]
	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(True)]
	public ConstructorInfo GetConstructor(Type[] types) { }

	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(True)]
	public ConstructorInfo[] GetConstructors() { }

	[ComVisible(True)]
	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	public abstract Type GetElementType() { }

	private void GetEnumData(out string[] enumNames, out Array enumValues) { }

	public virtual string GetEnumName(object value) { }

	public virtual string[] GetEnumNames() { }

	private Array GetEnumRawConstantValues() { }

	public virtual Type GetEnumUnderlyingType() { }

	public virtual Array GetEnumValues() { }

	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	public EventInfo GetEvent(string name) { }

	public abstract EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	public FieldInfo GetField(string name) { }

	public FieldInfo[] GetFields() { }

	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	public virtual Type[] GetGenericArguments() { }

	public virtual Type[] GetGenericParameterConstraints() { }

	public virtual Type GetGenericTypeDefinition() { }

	public override int GetHashCode() { }

	public Type GetInterface(string name) { }

	public abstract Type GetInterface(string name, bool ignoreCase) { }

	[ComVisible(True)]
	public virtual InterfaceMapping GetInterfaceMap(Type interfaceType) { }

	public abstract Type[] GetInterfaces() { }

	public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	public MemberInfo[] GetMember(string name) { }

	public abstract MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	public MethodInfo GetMethod(string name, Type[] types, ParameterModifier[] modifiers) { }

	public MethodInfo GetMethod(string name, Type[] types) { }

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr) { }

	public MethodInfo GetMethod(string name) { }

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers) { }

	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	public MethodInfo[] GetMethods() { }

	public abstract Type GetNestedType(string name, BindingFlags bindingAttr) { }

	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	public PropertyInfo GetProperty(string name, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr) { }

	public PropertyInfo GetProperty(string name, Type returnType) { }

	public PropertyInfo GetProperty(string name, Type returnType, Type[] types) { }

	public PropertyInfo GetProperty(string name) { }

	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	internal Type GetRootElementType() { }

	public Type GetType() { }

	public static Type GetType(string typeName) { }

	public static Type GetType(string typeName, bool throwOnError) { }

	public static Type GetType(string typeName, bool throwOnError, bool ignoreCase) { }

	public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError) { }

	public static TypeCode GetTypeCode(Type type) { }

	protected virtual TypeCode GetTypeCodeImpl() { }

	public static Type GetTypeFromHandle(RuntimeTypeHandle handle) { }

	public static RuntimeTypeHandle GetTypeHandle(object o) { }

	protected abstract bool HasElementTypeImpl() { }

	internal bool ImplementInterface(Type ifaceType) { }

	private static Type internal_from_handle(nint handle) { }

	internal virtual string InternalGetNameIfAvailable(ref Type rootCauseForFailure) { }

	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	protected abstract bool IsArrayImpl() { }

	public virtual bool IsAssignableFrom(Type c) { }

	protected abstract bool IsByRefImpl() { }

	protected abstract bool IsCOMObjectImpl() { }

	protected virtual bool IsContextfulImpl() { }

	public virtual bool IsEnumDefined(object value) { }

	public virtual bool IsEquivalentTo(Type other) { }

	public virtual bool IsInstanceOfType(object o) { }

	internal static bool IsIntegerType(Type t) { }

	protected virtual bool IsMarshalByRefImpl() { }

	protected abstract bool IsPointerImpl() { }

	protected abstract bool IsPrimitiveImpl() { }

	internal bool IsRuntimeImplemented() { }

	[ComVisible(True)]
	public virtual bool IsSubclassOf(Type c) { }

	protected virtual bool IsValueTypeImpl() { }

	public virtual Type MakeArrayType(int rank) { }

	public virtual Type MakeArrayType() { }

	public virtual Type MakeByRefType() { }

	public static Type MakeGenericSignatureType(Type genericTypeDefinition, Type[] typeArguments) { }

	public virtual Type MakeGenericType(Type[] typeArguments) { }

	public virtual Type MakePointerType() { }

	public static bool op_Equality(Type left, Type right) { }

	public static bool op_Inequality(Type left, Type right) { }

	public override string ToString() { }

}

