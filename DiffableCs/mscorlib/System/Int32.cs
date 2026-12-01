namespace System;

public struct int : T, HashMapHelper<T>, T, HashMapHelper<T>, T, HashMapHelper<T>
{
	private readonly int m_value; //Field offset: 0x0

	public int CompareTo(object value) { }

	public int CompareTo(int value) { }

	public override bool Equals(object obj) { }

	public bool Equals(int obj) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	public static int Parse(ReadOnlySpan<char> s, NumberStyles style = null, IFormatProvider provider = null) { }

	public static int Parse(string s, NumberStyles style, IFormatProvider provider) { }

	public static int Parse(string s, IFormatProvider provider) { }

	public static int Parse(string s, NumberStyles style) { }

	public static int Parse(string s) { }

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

	public string ToString(string format) { }

	public override string ToString() { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	public static bool TryParse(ReadOnlySpan<char> s, out int result) { }

	public static bool TryParse(string s, out int result) { }

	public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider, out int result) { }

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result) { }

}

