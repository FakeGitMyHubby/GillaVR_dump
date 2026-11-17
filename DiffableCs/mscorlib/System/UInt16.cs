namespace System;

[CLSCompliant(False)]
[IsReadOnly]
public struct ushort : T, TValue, T, TSource, T, TSource
{
	private readonly ushort m_value; //Field offset: 0x0

	public int CompareTo(object value) { }

	public int CompareTo(ushort value) { }

	public override bool Equals(object obj) { }

	[NonVersionable]
	public bool Equals(ushort obj) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	private static ushort Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	[CLSCompliant(False)]
	public static ushort Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[CLSCompliant(False)]
	public static ushort Parse(string s) { }

	[CLSCompliant(False)]
	public static ushort Parse(string s, IFormatProvider provider) { }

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

	public string ToString(IFormatProvider provider) { }

	public override string ToString() { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	[CLSCompliant(False)]
	public static bool TryParse(string s, out ushort result) { }

	[CLSCompliant(False)]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ushort result) { }

	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out ushort result) { }

}

