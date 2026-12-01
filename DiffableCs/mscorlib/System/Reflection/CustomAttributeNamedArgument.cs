namespace System.Reflection;

public struct CustomAttributeNamedArgument
{
	private readonly CustomAttributeTypedArgument <TypedValue>k__BackingField; //Field offset: 0x0
	private readonly bool <IsField>k__BackingField; //Field offset: 0x10
	private readonly string <MemberName>k__BackingField; //Field offset: 0x18
	private readonly Type _attributeType; //Field offset: 0x20
	private MemberInfo _lazyMemberInfo; //Field offset: 0x28

	public bool IsField
	{
		 get { } //Length: 8
	}

	public MemberInfo MemberInfo
	{
		 get { } //Length: 240
	}

	public string MemberName
	{
		 get { } //Length: 8
	}

	public CustomAttributeTypedArgument TypedValue
	{
		 get { } //Length: 12
	}

	internal CustomAttributeNamedArgument(Type attributeType, string memberName, bool isField, CustomAttributeTypedArgument typedValue) { }

	public CustomAttributeNamedArgument(MemberInfo memberInfo, object value) { }

	public CustomAttributeNamedArgument(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument) { }

	public override bool Equals(object obj) { }

	public bool get_IsField() { }

	public MemberInfo get_MemberInfo() { }

	public string get_MemberName() { }

	public CustomAttributeTypedArgument get_TypedValue() { }

	public override int GetHashCode() { }

	public static bool op_Equality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	public static bool op_Inequality(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right) { }

	public override string ToString() { }

}

