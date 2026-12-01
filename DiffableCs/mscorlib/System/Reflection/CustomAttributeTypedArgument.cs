namespace System.Reflection;

public struct CustomAttributeTypedArgument
{
	private readonly Type <ArgumentType>k__BackingField; //Field offset: 0x0
	private readonly object <Value>k__BackingField; //Field offset: 0x8

	public Type ArgumentType
	{
		 get { } //Length: 8
	}

	public object Value
	{
		 get { } //Length: 8
	}

	public CustomAttributeTypedArgument(object value) { }

	public CustomAttributeTypedArgument(Type argumentType, object value) { }

	private static object CanonicalizeValue(object value) { }

	public override bool Equals(object obj) { }

	public Type get_ArgumentType() { }

	public object get_Value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	public static bool op_Inequality(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right) { }

	public override string ToString() { }

	internal string ToString(bool typed) { }

}

