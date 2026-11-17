namespace System;

public static class BitConverter
{
	public struct Enumerator : T, T, T
	{
		private readonly T[] _array; //Field offset: 0x0
		private readonly int _start; //Field offset: 0x0
		private readonly int _end; //Field offset: 0x0
		private int _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 104
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 108
		}

		internal Enumerator(ArraySegment<T> arraySegment) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[Intrinsic]
	public static readonly bool IsLittleEndian; //Field offset: 0x0

	private static BitConverter() { }

	public static long DoubleToInt64Bits(double value) { }

	public static byte[] GetBytes(double value) { }

	public static byte[] GetBytes(float value) { }

	[CLSCompliant(False)]
	public static byte[] GetBytes(ulong value) { }

	[CLSCompliant(False)]
	public static byte[] GetBytes(uint value) { }

	public static byte[] GetBytes(bool value) { }

	public static byte[] GetBytes(long value) { }

	public static byte[] GetBytes(int value) { }

	public static byte[] GetBytes(short value) { }

	public static byte[] GetBytes(char value) { }

	[CLSCompliant(False)]
	public static byte[] GetBytes(ushort value) { }

	public static float Int32BitsToSingle(int value) { }

	public static double Int64BitsToDouble(long value) { }

	public static int SingleToInt32Bits(float value) { }

	public static double ToDouble(byte[] value, int startIndex) { }

	public static int ToInt32(ReadOnlySpan<byte> value) { }

	public static int ToInt32(byte[] value, int startIndex) { }

	public static long ToInt64(byte[] value, int startIndex) { }

	public static long ToInt64(ReadOnlySpan<byte> value) { }

	public static float ToSingle(byte[] value, int startIndex) { }

	public static string ToString(byte[] value, int startIndex, int length) { }

	public static string ToString(byte[] value) { }

	[CLSCompliant(False)]
	public static uint ToUInt32(byte[] value, int startIndex) { }

	[CLSCompliant(False)]
	public static ulong ToUInt64(byte[] value, int startIndex) { }

	[CLSCompliant(False)]
	public static bool TryWriteBytes(Span<byte> destination, uint value) { }

}

