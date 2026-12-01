namespace UnityEngine.InputSystem.Utilities;

public struct NamedValue : IList<JToken>
{
	public const string Separator = null; //Field offset: 0x0
	private string <name>k__BackingField; //Field offset: 0x0
	private PrimitiveValue <value>k__BackingField; //Field offset: 0x8

	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TypeCode type
	{
		 get { } //Length: 8
	}

	public PrimitiveValue value
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public static void ApplyAllToObject(object instance, TValue parameters) { }

	public void ApplyToObject(object instance) { }

	public NamedValue ConvertTo(TypeCode type) { }

	public override bool Equals(object obj) { }

	public bool Equals(NamedValue other) { }

	public static NamedValue From(string name, TValue value) { }

	public string get_name() { }

	public TypeCode get_type() { }

	public PrimitiveValue get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NamedValue left, NamedValue right) { }

	public static bool op_Inequality(NamedValue left, NamedValue right) { }

	public static NamedValue Parse(string str) { }

	public static NamedValue[] ParseMultiple(string parameterString) { }

	private static NamedValue ParseParameter(string parameterString, ref int index) { }

	public void set_name(string value) { }

	public void set_value(PrimitiveValue value) { }

	public override string ToString() { }

}

