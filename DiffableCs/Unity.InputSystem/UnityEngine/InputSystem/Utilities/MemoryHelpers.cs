namespace UnityEngine.InputSystem.Utilities;

internal static class MemoryHelpers
{
	public struct JsonValue : IList<IDtdDefaultAttributeInfo>
	{
		private struct Enumerator : IList<Face>, T, IList<GameObject>
		{
			public InlinedArray<TReturn> array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public TReturn Current
			{
				 get { } //Length: 64
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 120
			}

			public void Dispose() { }

			public TReturn get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

			private object System.Collections.IEnumerator.get_Current() { }

		}

		public JsonValueType type; //Field offset: 0x0
		public bool boolValue; //Field offset: 0x4
		public double realValue; //Field offset: 0x8
		public long integerValue; //Field offset: 0x10
		public JsonString stringValue; //Field offset: 0x18
		public List<JsonValue> arrayValue; //Field offset: 0x30
		public Dictionary<string, JsonValue> objectValue; //Field offset: 0x38
		public object anyValue; //Field offset: 0x40

		public override bool Equals(object obj) { }

		private static bool Equals(object obj, JsonValue value) { }

		public bool Equals(JsonValue other) { }

		public override int GetHashCode() { }

		public static bool op_Equality(JsonValue left, JsonValue right) { }

		public static JsonValue op_Implicit(JsonString str) { }

		public static JsonValue op_Implicit(bool val) { }

		public static JsonValue op_Implicit(long val) { }

		public static JsonValue op_Implicit(double val) { }

		public static JsonValue op_Implicit(string str) { }

		public static JsonValue op_Implicit(List<JsonValue> array) { }

		public static JsonValue op_Implicit(Dictionary<string, JsonValue> obj) { }

		public static JsonValue op_Implicit(Enum val) { }

		public static bool op_Inequality(JsonValue left, JsonValue right) { }

		public bool ToBoolean() { }

		public double ToDouble() { }

		public long ToInteger() { }

		public override string ToString() { }

	}


	public static uint AlignNatural(uint offset, uint sizeInBytes) { }

	public static bool Compare(void* ptr1, void* ptr2, BitRegion region) { }

	public static uint ComputeFollowingByteOffset(uint byteOffset, uint sizeInBits) { }

	public static bool MemCmpBitRegion(void* ptr1, void* ptr2, uint bitOffset, uint bitCount, void* mask = null) { }

	public static void MemCpyBitRegion(void* destination, void* source, uint bitOffset, uint bitCount) { }

	public static void MemCpyMasked(void* destination, void* source, int numBytes, void* mask) { }

	public static void MemSet(void* destination, int numBytes, byte value) { }

	public static int ReadExcessKMultipleBitsAsInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static float ReadMultipleBitsAsNormalizedUInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static uint ReadMultipleBitsAsUInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static bool ReadSingleBit(void* ptr, uint bitOffset) { }

	public static int ReadTwosComplementMultipleBitsAsInt(void* ptr, uint bitOffset, uint bitCount) { }

	public static void SetBitsInBuffer(void* buffer, int byteOffset, int bitOffset, int sizeInBits, bool value) { }

	public static void Swap(ref TValue a, ref TValue b) { }

	public static void WriteIntAsExcessKMultipleBits(void* ptr, uint bitOffset, uint bitCount, int value) { }

	public static void WriteIntAsTwosComplementMultipleBits(void* ptr, uint bitOffset, uint bitCount, int value) { }

	public static void WriteNormalizedUIntAsMultipleBits(void* ptr, uint bitOffset, uint bitCount, float value) { }

	public static void WriteSingleBit(void* ptr, uint bitOffset, bool value) { }

	public static void WriteUIntAsMultipleBits(void* ptr, uint bitOffset, uint bitCount, uint value) { }

}

