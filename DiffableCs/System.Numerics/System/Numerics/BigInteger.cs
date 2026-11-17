namespace System.Numerics;

[IsReadOnly]
public struct BigInteger : T, IEquatable<T>, T, IEquatable<T>
{
	private static readonly BigInteger s_bnMinInt; //Field offset: 0x0
	private static readonly BigInteger s_bnOneInt; //Field offset: 0x10
	private static readonly BigInteger s_bnZeroInt; //Field offset: 0x20
	private static readonly BigInteger s_bnMinusOneInt; //Field offset: 0x30
	private static readonly byte[] s_success; //Field offset: 0x40
	internal readonly int _sign; //Field offset: 0x0
	internal readonly uint[] _bits; //Field offset: 0x8

	public bool IsEven
	{
		 get { } //Length: 44
	}

	public bool IsZero
	{
		 get { } //Length: 16
	}

	public static BigInteger MinusOne
	{
		 get { } //Length: 88
	}

	public int Sign
	{
		 get { } //Length: 20
	}

	public static BigInteger Zero
	{
		 get { } //Length: 88
	}

	private static BigInteger() { }

	internal BigInteger(uint[] value, bool negative) { }

	internal BigInteger(int n, uint[] rgu) { }

	public BigInteger(ReadOnlySpan<byte> value, bool isUnsigned = null, bool isBigEndian = null) { }

	[CLSCompliant(False)]
	public BigInteger(byte[] value) { }

	public BigInteger(decimal value) { }

	public BigInteger(int value) { }

	public BigInteger(float value) { }

	[CLSCompliant(False)]
	public BigInteger(ulong value) { }

	public BigInteger(long value) { }

	[CLSCompliant(False)]
	public BigInteger(uint value) { }

	public BigInteger(double value) { }

	private static BigInteger Add(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign) { }

	public int CompareTo(BigInteger other) { }

	public int CompareTo(long other) { }

	public int CompareTo(object obj) { }

	public override bool Equals(object obj) { }

	public bool Equals(long other) { }

	public bool Equals(BigInteger other) { }

	public bool get_IsEven() { }

	public bool get_IsZero() { }

	public static BigInteger get_MinusOne() { }

	public int get_Sign() { }

	public static BigInteger get_Zero() { }

	internal static int GetDiffLength(uint[] rgu1, uint[] rgu2, int cu) { }

	public override int GetHashCode() { }

	private static bool GetPartsForBitManipulation(ref BigInteger x, out uint[] xd, out int xl) { }

	public static BigInteger ModPow(BigInteger value, BigInteger exponent, BigInteger modulus) { }

	public static BigInteger op_Addition(BigInteger left, BigInteger right) { }

	public static BigInteger op_Division(BigInteger dividend, BigInteger divisor) { }

	public static bool op_Equality(BigInteger left, long right) { }

	public static short op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static ushort op_Explicit(BigInteger value) { }

	public static int op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static sbyte op_Explicit(BigInteger value) { }

	public static decimal op_Explicit(BigInteger value) { }

	public static long op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static ulong op_Explicit(BigInteger value) { }

	public static float op_Explicit(BigInteger value) { }

	public static double op_Explicit(BigInteger value) { }

	public static byte op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static uint op_Explicit(BigInteger value) { }

	public static bool op_GreaterThanOrEqual(BigInteger left, BigInteger right) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(ulong value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(ushort value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(uint value) { }

	public static BigInteger op_Implicit(long value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(sbyte value) { }

	public static BigInteger op_Implicit(byte value) { }

	public static BigInteger op_Implicit(short value) { }

	public static BigInteger op_Implicit(int value) { }

	public static bool op_Inequality(BigInteger left, long right) { }

	public static bool op_Inequality(BigInteger left, BigInteger right) { }

	public static BigInteger op_LeftShift(BigInteger value, int shift) { }

	public static bool op_LessThan(BigInteger left, long right) { }

	public static bool op_LessThan(long left, BigInteger right) { }

	public static bool op_LessThanOrEqual(BigInteger left, long right) { }

	public static bool op_LessThanOrEqual(BigInteger left, BigInteger right) { }

	public static bool op_LessThanOrEqual(long left, BigInteger right) { }

	public static BigInteger op_Modulus(BigInteger dividend, BigInteger divisor) { }

	public static BigInteger op_Multiply(BigInteger left, BigInteger right) { }

	public static BigInteger op_RightShift(BigInteger value, int shift) { }

	public static BigInteger op_Subtraction(BigInteger left, BigInteger right) { }

	public static BigInteger op_UnaryNegation(BigInteger value) { }

	public static BigInteger Parse(string value, NumberStyles style, IFormatProvider provider) { }

	public static BigInteger Parse(string value, IFormatProvider provider) { }

	private static BigInteger Subtract(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign) { }

	public byte[] ToByteArray(bool isUnsigned = null, bool isBigEndian = null) { }

	public byte[] ToByteArray() { }

	public override string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public string ToString(string format, IFormatProvider provider) { }

	private byte[] TryGetBytes(GetBytesMode mode, Span<byte> destination, bool isUnsigned, bool isBigEndian, ref int bytesWritten) { }

	public bool TryWriteBytes(Span<byte> destination, out int bytesWritten, bool isUnsigned = null, bool isBigEndian = null) { }

	internal bool TryWriteOrCountBytes(Span<byte> destination, out int bytesWritten, bool isUnsigned = null, bool isBigEndian = null) { }

}

