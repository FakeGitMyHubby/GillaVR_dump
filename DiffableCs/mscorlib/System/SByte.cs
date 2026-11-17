namespace System;

[CLSCompliant(False)]
[IsReadOnly]
public struct sbyte : T, T, T, TContainer, T, TContainer
{
	private readonly sbyte m_value; //Field offset: 0x0

	public int CompareTo(object obj) { }

	public int CompareTo(sbyte value) { }

	public override bool Equals(object obj) { }

	[NonVersionable]
	public bool Equals(sbyte obj) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	[CLSCompliant(False)]
	public static sbyte Parse(string s, IFormatProvider provider) { }

	[CLSCompliant(False)]
	public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	private static sbyte Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider provider) { }

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out sbyte result) { }

	[CLSCompliant(False)]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out sbyte result) { }

	[CLSCompliant(False)]
	public static bool TryParse(string s, out sbyte result) { }

}

