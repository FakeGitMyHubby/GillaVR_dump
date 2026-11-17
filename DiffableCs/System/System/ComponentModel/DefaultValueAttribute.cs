namespace System.ComponentModel;

[AttributeUsage(32767)]
public class DefaultValueAttribute : Attribute
{
	private static object s_convertFromInvariantString; //Field offset: 0x0
	private object _value; //Field offset: 0x10

	public virtual object Value
	{
		 get { } //Length: 8
	}

	public DefaultValueAttribute(Type type, string value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(ulong value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(uint value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(ushort value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(sbyte value) { }

	public DefaultValueAttribute(object value) { }

	public DefaultValueAttribute(bool value) { }

	public DefaultValueAttribute(string value) { }

	public DefaultValueAttribute(float value) { }

	public DefaultValueAttribute(long value) { }

	public DefaultValueAttribute(int value) { }

	public DefaultValueAttribute(short value) { }

	public DefaultValueAttribute(byte value) { }

	public DefaultValueAttribute(char value) { }

	public DefaultValueAttribute(double value) { }

	[CompilerGenerated]
	internal static bool <.ctor>g__TryConvertFromInvariantString|2_0(Type typeToConvert, string stringValue, out object conversionResult) { }

	public override bool Equals(object obj) { }

	public virtual object get_Value() { }

	public override int GetHashCode() { }

	protected void SetValue(object value) { }

}

