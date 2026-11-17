namespace Mono.Math;

internal class BigInteger
{
	public delegate KeyGeneratedEventHandler
	{

		public KeyGeneratedEventHandler(object object, nint method) { }

		public virtual void Invoke(object sender, EventArgs e) { }

	}

	internal sealed class ModulusRing
	{
		private BigInteger mod; //Field offset: 0x10
		private BigInteger constant; //Field offset: 0x18

		public ModulusRing(BigInteger modulus) { }

		public void BarrettReduction(BigInteger x) { }

		public BigInteger Difference(BigInteger a, BigInteger b) { }

		public BigInteger Multiply(BigInteger a, BigInteger b) { }

		public BigInteger Pow(BigInteger a, BigInteger k) { }

		public BigInteger Pow(uint b, BigInteger exp) { }

	}

	public enum Sign : int
	{
		Negative = null,
		Zero = null,
		Positive = null,
	}

	internal static readonly uint[] smallPrimes; //Field offset: 0x0
	private static RandomNumberGenerator rng; //Field offset: 0x8
	private uint length; //Field offset: 0x10
	private uint[] data; //Field offset: 0x18

	private static RandomNumberGenerator Rng
	{
		 get { } //Length: 172
	}

	private static BigInteger() { }

	public BigInteger(uint ui) { }

	public BigInteger(byte[] inData) { }

	public BigInteger(Sign sign, uint len) { }

	public BigInteger(BigInteger bi) { }

	public BigInteger(BigInteger bi, uint len) { }

	public int BitCount() { }

	public void Clear() { }

	public override bool Equals(object o) { }

	public static BigInteger GeneratePseudoPrime(int bits) { }

	public static BigInteger GenerateRandom(int bits) { }

	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	private static RandomNumberGenerator get_Rng() { }

	public byte[] GetBytes() { }

	public override int GetHashCode() { }

	public void Incr2() { }

	public bool IsProbablePrime() { }

	public int LowestSetBit() { }

	public BigInteger ModInverse(BigInteger modulus) { }

	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	private void Normalize() { }

	public static BigInteger op_Addition(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	public static bool op_Equality(BigInteger bi1, uint ui) { }

	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Implicit(uint value) { }

	public static BigInteger op_Implicit(int value) { }

	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	public static uint op_Modulus(BigInteger bi, uint ui) { }

	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	public static BigInteger op_Multiply(BigInteger bi, int i) { }

	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	public void Randomize() { }

	public void Randomize(RandomNumberGenerator rng) { }

	public void SetBit(uint bitNum, bool value) { }

	public void SetBit(uint bitNum) { }

	public bool TestBit(int bitNum) { }

	public bool TestBit(uint bitNum) { }

	public string ToString(uint radix) { }

	public string ToString(uint radix, string characterSet) { }

	public override string ToString() { }

}

