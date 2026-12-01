namespace System;

public struct double : T, Func<Vector3, Vector3, ValueTuple<int, int, EventModifiers, Nullable<int>>, EventBase>, T, Func<Vector3, Vector3, Event, EventBase>, T, Func<EventEntry, int, Object, bool>
{
	private readonly double m_value; //Field offset: 0x0

	public int CompareTo(object value) { }

	public int CompareTo(double value) { }

	public override bool Equals(object obj) { }

	public bool Equals(double obj) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	public static bool IsFinite(double d) { }

	public static bool IsInfinity(double d) { }

	public static bool IsNaN(double d) { }

	public static bool IsNegative(double d) { }

	public static bool IsNegativeInfinity(double d) { }

	public static bool IsPositiveInfinity(double d) { }

	public static bool IsSubnormal(double d) { }

	public static double Parse(string s, IFormatProvider provider) { }

	public static double Parse(string s) { }

	public static double Parse(string s, NumberStyles style, IFormatProvider provider) { }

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

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider provider) { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out double result) { }

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result) { }

	public static bool TryParse(string s, out double result) { }

}

