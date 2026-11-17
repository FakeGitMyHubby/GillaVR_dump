namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
internal static class FixedStringUtils
{
	public struct Enumerator : T
	{
		private FixedString4096Bytes target; //Field offset: 0x0
		private int offset; //Field offset: 0x1000
		private Rune current; //Field offset: 0x1004

		public Rune Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public Enumerator(FixedString4096Bytes other) { }

		public void Dispose() { }

		public Rune get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}


	internal static ParseError Base10ToBase2(ref float output, ulong mantissa10, int exponent10) { }

	internal static void Base2ToBase10(ref ulong mantissa10, ref int exponent10, float input) { }

}

