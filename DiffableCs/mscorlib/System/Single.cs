namespace System;

[IsReadOnly]
public struct float : T, PassData, T, Type, T, DescType
{
	private readonly float m_value; //Field offset: 0x0

	public int CompareTo(float value) { }

	public int CompareTo(object value) { }

	public override bool Equals(object obj) { }

	public bool Equals(float obj) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	[NonVersionable]
	public static bool IsFinite(float f) { }

	[NonVersionable]
	public static bool IsInfinity(float f) { }

	[NonVersionable]
	public static bool IsNaN(float f) { }

	[NonVersionable]
	public static bool IsNegative(float f) { }

	[NonVersionable]
	public static bool IsNegativeInfinity(float f) { }

	[NonVersionable]
	public static bool IsPositiveInfinity(float f) { }

	public static float Parse(string s, IFormatProvider provider) { }

	public static float Parse(string s, NumberStyles style, IFormatProvider provider) { }

	public static float Parse(string s) { }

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

	public string ToString(string format) { }

	public string ToString(IFormatProvider provider) { }

	public override string ToString() { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider, out float result) { }

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result) { }

	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out float result) { }

	public static bool TryParse(string s, out float result) { }

}

