namespace System.Xml;

internal class BinHexDecoder : IncrementalReadDecoder
{
	private byte[] buffer; //Field offset: 0x10
	private int startIndex; //Field offset: 0x18
	private int curIndex; //Field offset: 0x1C
	private int endIndex; //Field offset: 0x20
	private bool hasHalfByteCached; //Field offset: 0x24
	private byte cachedHalfByte; //Field offset: 0x25

	internal override int DecodedCount
	{
		 get { } //Length: 12
	}

	internal override bool IsFull
	{
		 get { } //Length: 16
	}

	public BinHexDecoder() { }

	internal override int Decode(char[] chars, int startPos, int len) { }

	internal override int Decode(string str, int startPos, int len) { }

	public static byte[] Decode(char[] chars, bool allowOddChars) { }

	private static void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, ref bool hasHalfByteCached, ref byte cachedHalfByte, out int charsDecoded, out int bytesDecoded) { }

	internal override int get_DecodedCount() { }

	internal override bool get_IsFull() { }

	internal override void Reset() { }

	internal override void SetNextOutputBuffer(Array buffer, int index, int count) { }

}

