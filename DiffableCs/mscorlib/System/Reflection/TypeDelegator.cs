namespace System.Reflection;

public class TypeDelegator : TypeInfo
{
	protected Type typeImpl; //Field offset: 0x18

	public override Assembly Assembly
	{
		 get { } //Length: 32
	}

	public override string AssemblyQualifiedName
	{
		 get { } //Length: 32
	}

	public override Type BaseType
	{
		 get { } //Length: 32
	}

	public override string FullName
	{
		 get { } //Length: 32
	}

	public override bool IsCollectible
	{
		 get { } //Length: 32
	}

	public override bool IsConstructedGenericType
	{
		 get { } //Length: 32
	}

	public override bool IsGenericMethodParameter
	{
		 get { } //Length: 32
	}

	public override bool IsSZArray
	{
		 get { } //Length: 32
	}

	public override int MetadataToken
	{
		 get { } //Length: 32
	}

	public override Module Module
	{
		 get { } //Length: 32
	}

	public override string Name
	{
		 get { } //Length: 28
	}

	public override string Namespace
	{
		 get { } //Length: 32
	}

	public override RuntimeTypeHandle TypeHandle
	{
		 get { } //Length: 32
	}

	public override Type UnderlyingSystemType
	{
		 get { } //Length: 32
	}

	public TypeDelegator(Type delegatingType) { }

	public override Assembly get_Assembly() { }

	public override string get_AssemblyQualifiedName() { }

	public override Type get_BaseType() { }

	public override string get_FullName() { }

	public override bool get_IsCollectible() { }

	public override bool get_IsConstructedGenericType() { }

	public override bool get_IsGenericMethodParameter() { }

	public override bool get_IsSZArray() { }

	public override int get_MetadataToken() { }

	public override Module get_Module() { }

	public override string get_Name() { }

	public override string get_Namespace() { }

	public override RuntimeTypeHandle get_TypeHandle() { }

	public override Type get_UnderlyingSystemType() { }

	protected override TypeAttributes GetAttributeFlagsImpl() { }

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[ComVisible(True)]
	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	public override object[] GetCustomAttributes(bool inherit) { }

	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public override Type GetElementType() { }

	public override EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	public override EventInfo[] GetEvents(BindingFlags bindingAttr) { }

	public override FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	public override FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	public override Type GetInterface(string name, bool ignoreCase) { }

	[ComVisible(True)]
	public override InterfaceMapping GetInterfaceMap(Type interfaceType) { }

	public override Type[] GetInterfaces() { }

	public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	public override MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	public override MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	public override Type GetNestedType(string name, BindingFlags bindingAttr) { }

	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	protected override bool HasElementTypeImpl() { }

	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters) { }

	protected override bool IsArrayImpl() { }

	protected override bool IsByRefImpl() { }

	protected override bool IsCOMObjectImpl() { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	protected override bool IsPointerImpl() { }

	protected override bool IsPrimitiveImpl() { }

	protected override bool IsValueTypeImpl() { }

}

