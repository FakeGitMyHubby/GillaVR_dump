namespace System.Reflection;

internal abstract class SignatureType : Type
{

	public sealed override Assembly Assembly
	{
		 get { } //Length: 76
	}

	public sealed override string AssemblyQualifiedName
	{
		 get { } //Length: 8
	}

	public sealed override Type BaseType
	{
		 get { } //Length: 76
	}

	public abstract bool ContainsGenericParameters
	{
		 get { } //Length: 0
	}

	public sealed override MethodBase DeclaringMethod
	{
		 get { } //Length: 76
	}

	public sealed override Type DeclaringType
	{
		 get { } //Length: 76
	}

	internal abstract SignatureType ElementType
	{
		 get { } //Length: 0
	}

	public sealed override string FullName
	{
		 get { } //Length: 8
	}

	public sealed override GenericParameterAttributes GenericParameterAttributes
	{
		 get { } //Length: 76
	}

	public abstract int GenericParameterPosition
	{
		 get { } //Length: 0
	}

	public abstract Type[] GenericTypeArguments
	{
		 get { } //Length: 0
	}

	public abstract bool IsConstructedGenericType
	{
		 get { } //Length: 0
	}

	public sealed override bool IsEnum
	{
		 get { } //Length: 76
	}

	public abstract bool IsGenericMethodParameter
	{
		 get { } //Length: 0
	}

	public abstract bool IsGenericParameter
	{
		 get { } //Length: 0
	}

	public sealed override bool IsGenericType
	{
		 get { } //Length: 64
	}

	public abstract bool IsGenericTypeDefinition
	{
		 get { } //Length: 0
	}

	public sealed override bool IsSerializable
	{
		 get { } //Length: 76
	}

	public sealed override bool IsSignatureType
	{
		 get { } //Length: 8
	}

	public abstract bool IsSZArray
	{
		 get { } //Length: 0
	}

	public abstract bool IsVariableBoundArray
	{
		 get { } //Length: 0
	}

	public sealed override MemberTypes MemberType
	{
		 get { } //Length: 8
	}

	public sealed override int MetadataToken
	{
		 get { } //Length: 76
	}

	public sealed override Module Module
	{
		 get { } //Length: 76
	}

	public abstract string Name
	{
		 get { } //Length: 0
	}

	public abstract string Namespace
	{
		 get { } //Length: 0
	}

	public sealed override Type ReflectedType
	{
		 get { } //Length: 76
	}

	public sealed override RuntimeTypeHandle TypeHandle
	{
		 get { } //Length: 76
	}

	public sealed override Type UnderlyingSystemType
	{
		 get { } //Length: 4
	}

	protected SignatureType() { }

	public sealed override Assembly get_Assembly() { }

	public sealed override string get_AssemblyQualifiedName() { }

	public sealed override Type get_BaseType() { }

	public abstract bool get_ContainsGenericParameters() { }

	public sealed override MethodBase get_DeclaringMethod() { }

	public sealed override Type get_DeclaringType() { }

	internal abstract SignatureType get_ElementType() { }

	public sealed override string get_FullName() { }

	public sealed override GenericParameterAttributes get_GenericParameterAttributes() { }

	public abstract int get_GenericParameterPosition() { }

	public abstract Type[] get_GenericTypeArguments() { }

	public abstract bool get_IsConstructedGenericType() { }

	public sealed override bool get_IsEnum() { }

	public abstract bool get_IsGenericMethodParameter() { }

	public abstract bool get_IsGenericParameter() { }

	public sealed override bool get_IsGenericType() { }

	public abstract bool get_IsGenericTypeDefinition() { }

	public sealed override bool get_IsSerializable() { }

	public sealed override bool get_IsSignatureType() { }

	public abstract bool get_IsSZArray() { }

	public abstract bool get_IsVariableBoundArray() { }

	public sealed override MemberTypes get_MemberType() { }

	public sealed override int get_MetadataToken() { }

	public sealed override Module get_Module() { }

	public abstract string get_Name() { }

	public abstract string get_Namespace() { }

	public sealed override Type get_ReflectedType() { }

	public sealed override RuntimeTypeHandle get_TypeHandle() { }

	public sealed override Type get_UnderlyingSystemType() { }

	public abstract int GetArrayRank() { }

	protected sealed override TypeAttributes GetAttributeFlagsImpl() { }

	protected sealed override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	public sealed override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	public sealed override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public sealed override object[] GetCustomAttributes(bool inherit) { }

	public sealed override Type GetElementType() { }

	public sealed override string GetEnumName(object value) { }

	public sealed override string[] GetEnumNames() { }

	public sealed override Type GetEnumUnderlyingType() { }

	public sealed override Array GetEnumValues() { }

	public sealed override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	public sealed override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	public sealed override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	public sealed override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	public abstract Type[] GetGenericArguments() { }

	public sealed override Type[] GetGenericParameterConstraints() { }

	public abstract Type GetGenericTypeDefinition() { }

	public sealed override Type GetInterface(string name, bool ignoreCase) { }

	public sealed override InterfaceMapping GetInterfaceMap(Type interfaceType) { }

	public sealed override Type[] GetInterfaces() { }

	public sealed override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	public sealed override MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	public sealed override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	protected sealed override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	public sealed override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	public sealed override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	public sealed override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	protected sealed override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	protected sealed override TypeCode GetTypeCodeImpl() { }

	protected abstract bool HasElementTypeImpl() { }

	public sealed override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	protected abstract bool IsArrayImpl() { }

	public sealed override bool IsAssignableFrom(Type c) { }

	protected abstract bool IsByRefImpl() { }

	protected sealed override bool IsCOMObjectImpl() { }

	protected sealed override bool IsContextfulImpl() { }

	public sealed override bool IsDefined(Type attributeType, bool inherit) { }

	public sealed override bool IsEnumDefined(object value) { }

	public sealed override bool IsEquivalentTo(Type other) { }

	public sealed override bool IsInstanceOfType(object o) { }

	protected sealed override bool IsMarshalByRefImpl() { }

	protected abstract bool IsPointerImpl() { }

	protected sealed override bool IsPrimitiveImpl() { }

	public sealed override bool IsSubclassOf(Type c) { }

	protected sealed override bool IsValueTypeImpl() { }

	public sealed override Type MakeArrayType(int rank) { }

	public sealed override Type MakeArrayType() { }

	public sealed override Type MakeByRefType() { }

	public sealed override Type MakeGenericType(Type[] typeArguments) { }

	public sealed override Type MakePointerType() { }

	public abstract string ToString() { }

}

