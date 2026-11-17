namespace System;

[IsReadOnly]
public struct decimal : T, T, T, T, T1, T, T1
{
	private struct Buf24
	{
		public uint U0; //Field offset: 0x0
		private ulong ulo64LE; //Field offset: 0x0
		public uint U1; //Field offset: 0x4
		public uint U2; //Field offset: 0x8
		private ulong umid64LE; //Field offset: 0x8
		public uint U3; //Field offset: 0xC
		public uint U4; //Field offset: 0x10
		private ulong uhigh64LE; //Field offset: 0x10
		public uint U5; //Field offset: 0x14

		public ulong High64
		{
			 set { } //Length: 8
		}

		public ulong Low64
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ulong Mid64
		{
			 set { } //Length: 8
		}

		public ulong get_Low64() { }

		public void set_High64(ulong value) { }

		public void set_Low64(ulong value) { }

		public void set_Mid64(ulong value) { }

	}

	[DecimalConstant(0, 0, 0, 0, 0)]
	public static readonly decimal Zero; //Field offset: 0x0
	[DecimalConstant(0, 0, 0, 0, 1)]
	public static readonly decimal One; //Field offset: 0x10
	[DecimalConstant(0, 128, 0, 0, 1)]
	public static readonly decimal MinusOne; //Field offset: 0x20
	[DecimalConstant(0, 0, 4294967295, 4294967295, 4294967295)]
	public static readonly decimal MaxValue; //Field offset: 0x30
	[DecimalConstant(0, 128, 4294967295, 4294967295, 4294967295)]
	public static readonly decimal MinValue; //Field offset: 0x40
	private readonly int flags; //Field offset: 0x0
	private readonly int hi; //Field offset: 0x4
	private readonly int lo; //Field offset: 0x8
	private readonly ulong ulomidLE; //Field offset: 0x8
	private readonly int mid; //Field offset: 0xC

	internal uint High
	{
		 get { } //Length: 8
	}

	internal bool IsNegative
	{
		 get { } //Length: 12
	}

	internal uint Low
	{
		 get { } //Length: 8
	}

	private ulong Low64
	{
		 get { } //Length: 60
	}

	internal uint Mid
	{
		 get { } //Length: 8
	}

	internal int Scale
	{
		 get { } //Length: 8
	}

	private static decimal() { }

	public decimal(int lo, int mid, int hi, bool isNegative, byte scale) { }

	public decimal(int[] bits) { }

	public decimal(double value) { }

	public decimal(float value) { }

	[CLSCompliant(False)]
	public decimal(ulong value) { }

	public decimal(long value) { }

	private decimal(in decimal d, int flags) { }

	[CLSCompliant(False)]
	public decimal(uint value) { }

	public decimal(int value) { }

	internal static decimal Abs(ref decimal d) { }

	public static decimal Add(decimal d1, decimal d2) { }

	private static DecCalc AsMutable(ref decimal d) { }

	public static int Compare(decimal d1, decimal d2) { }

	public int CompareTo(object value) { }

	public int CompareTo(decimal value) { }

	internal static uint DecDivMod1E9(ref decimal value) { }

	public static decimal Divide(decimal d1, decimal d2) { }

	public override bool Equals(object value) { }

	public bool Equals(decimal value) { }

	internal uint get_High() { }

	internal bool get_IsNegative() { }

	internal uint get_Low() { }

	private ulong get_Low64() { }

	internal uint get_Mid() { }

	internal int get_Scale() { }

	public static int[] GetBits(decimal d) { }

	public override int GetHashCode() { }

	public TypeCode GetTypeCode() { }

	private static bool IsValid(int flags) { }

	internal static decimal Max(ref decimal d1, ref decimal d2) { }

	internal static decimal Min(ref decimal d1, ref decimal d2) { }

	public static decimal Multiply(decimal d1, decimal d2) { }

	public static decimal Negate(decimal d) { }

	public static decimal op_Addition(decimal d1, decimal d2) { }

	public static decimal op_Division(decimal d1, decimal d2) { }

	public static bool op_Equality(decimal d1, decimal d2) { }

	public static decimal op_Explicit(float value) { }

	public static decimal op_Explicit(double value) { }

	public static int op_Explicit(decimal value) { }

	[CLSCompliant(False)]
	public static ulong op_Explicit(decimal value) { }

	public static long op_Explicit(decimal value) { }

	public static double op_Explicit(decimal value) { }

	public static float op_Explicit(decimal value) { }

	public static bool op_GreaterThan(decimal d1, decimal d2) { }

	public static bool op_GreaterThanOrEqual(decimal d1, decimal d2) { }

	[CLSCompliant(False)]
	public static decimal op_Implicit(sbyte value) { }

	[CLSCompliant(False)]
	public static decimal op_Implicit(ulong value) { }

	public static decimal op_Implicit(long value) { }

	[CLSCompliant(False)]
	public static decimal op_Implicit(uint value) { }

	public static decimal op_Implicit(char value) { }

	[CLSCompliant(False)]
	public static decimal op_Implicit(ushort value) { }

	public static decimal op_Implicit(short value) { }

	public static decimal op_Implicit(byte value) { }

	public static decimal op_Implicit(int value) { }

	public static decimal op_Increment(decimal d) { }

	public static bool op_Inequality(decimal d1, decimal d2) { }

	public static bool op_LessThan(decimal d1, decimal d2) { }

	public static bool op_LessThanOrEqual(decimal d1, decimal d2) { }

	public static decimal op_Multiply(decimal d1, decimal d2) { }

	public static decimal op_Subtraction(decimal d1, decimal d2) { }

	public static decimal op_UnaryNegation(decimal d) { }

	public static decimal Parse(string s, IFormatProvider provider) { }

	public static decimal Parse(string s, NumberStyles style, IFormatProvider provider) { }

	private static decimal Round(ref decimal d, int decimals, MidpointRounding mode) { }

	public static decimal Round(decimal d, int decimals) { }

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

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	public static byte ToByte(decimal value) { }

	public static double ToDouble(decimal d) { }

	public static short ToInt16(decimal value) { }

	public static int ToInt32(decimal d) { }

	public static long ToInt64(decimal d) { }

	[CLSCompliant(False)]
	public static sbyte ToSByte(decimal value) { }

	public static float ToSingle(decimal d) { }

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider provider) { }

	[CLSCompliant(False)]
	public static ushort ToUInt16(decimal value) { }

	[CLSCompliant(False)]
	public static uint ToUInt32(decimal d) { }

	[CLSCompliant(False)]
	public static ulong ToUInt64(decimal d) { }

	public static decimal Truncate(decimal d) { }

	private static void Truncate(ref decimal d) { }

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null) { }

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out decimal result) { }

}

