namespace System.Numerics;

internal static class BigIntegerCalculator
{
	internal struct BitsBuffer
	{
		private uint[] _bits; //Field offset: 0x0
		private int _length; //Field offset: 0x8

		public BitsBuffer(int size, uint value) { }

		public BitsBuffer(int size, uint[] value) { }

		private void Apply(ref BitsBuffer temp, int maxLength) { }

		public uint[] GetBits() { }

		public int GetSize() { }

		public void MultiplySelf(ref BitsBuffer value, ref BitsBuffer temp) { }

		public void Reduce(ref FastReducer reducer) { }

		public void Reduce(uint[] modulus) { }

		public void SquareSelf(ref BitsBuffer temp) { }

	}

	private enum GetBytesMode : int
	{
		AllocateArray = null,
		Count = null,
		Span = null,
	}

	private static int ReducerThreshold; //Field offset: 0x0
	private static int SquareThreshold; //Field offset: 0x4
	private static int AllocationThreshold; //Field offset: 0x8
	private static int MultiplyThreshold; //Field offset: 0xC

	private static BigIntegerCalculator() { }

	private static int ActualLength(uint[] value, int length) { }

	private static int ActualLength(uint[] value) { }

	public static uint[] Add(uint[] left, uint right) { }

	private static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength) { }

	public static uint[] Add(uint[] left, uint[] right) { }

	private static uint AddDivisor(uint* left, int leftLength, uint* right, int rightLength) { }

	private static void AddSelf(uint* left, int leftLength, uint* right, int rightLength) { }

	public static int Compare(uint[] left, uint[] right) { }

	private static int Compare(uint* left, int leftLength, uint* right, int rightLength) { }

	private static uint[] CreateCopy(uint[] value) { }

	private static void Divide(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength) { }

	public static uint[] Divide(uint[] left, uint right) { }

	public static uint[] Divide(uint[] left, uint[] right) { }

	private static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo) { }

	private static int LeadingZeros(uint value) { }

	public static uint[] Multiply(uint[] left, uint[] right) { }

	private static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength) { }

	public static uint[] Multiply(uint[] left, uint right) { }

	public static uint[] Pow(uint value, uint[] power, uint[] modulus) { }

	public static uint[] Pow(uint[] value, uint power, uint[] modulus) { }

	public static uint[] Pow(uint value, uint power, uint[] modulus) { }

	public static uint Pow(uint[] value, uint[] power, uint modulus) { }

	public static uint Pow(uint value, uint[] power, uint modulus) { }

	public static uint Pow(uint[] value, uint power, uint modulus) { }

	public static uint Pow(uint value, uint power, uint modulus) { }

	public static uint[] Pow(uint[] value, uint[] power, uint[] modulus) { }

	private static void PowCore(uint power, uint[] modulus, ref BitsBuffer value, ref BitsBuffer result, ref BitsBuffer temp) { }

	private static void PowCore(uint power, ref FastReducer reducer, ref BitsBuffer value, ref BitsBuffer result, ref BitsBuffer temp) { }

	private static void PowCore(uint[] power, ref FastReducer reducer, ref BitsBuffer value, ref BitsBuffer result, ref BitsBuffer temp) { }

	private static void PowCore(uint[] power, uint[] modulus, ref BitsBuffer value, ref BitsBuffer result, ref BitsBuffer temp) { }

	private static uint PowCore(uint[] power, uint modulus, ulong value, ulong result) { }

	private static uint[] PowCore(uint[] power, uint[] modulus, ref BitsBuffer value) { }

	private static uint PowCore(uint power, uint modulus, ulong value, ulong result) { }

	private static uint[] PowCore(uint power, uint[] modulus, ref BitsBuffer value) { }

	public static uint[] Remainder(uint[] left, uint[] right) { }

	public static uint Remainder(uint[] left, uint right) { }

	public static uint[] Square(uint[] value) { }

	private static void Square(uint* value, int valueLength, uint* bits, int bitsLength) { }

	private static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength) { }

	public static uint[] Subtract(uint[] left, uint[] right) { }

	public static uint[] Subtract(uint[] left, uint right) { }

	private static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength) { }

	private static uint SubtractDivisor(uint* left, int leftLength, uint* right, int rightLength, ulong q) { }

	private static void SubtractSelf(uint* left, int leftLength, uint* right, int rightLength) { }

}

