namespace System.Xml;

internal class Base64Decoder : IncrementalReadDecoder
{
	private static readonly string CharsBase64; //Field offset: 0x0
	private static readonly byte[] MapBase64; //Field offset: 0x8
	private byte[] buffer; //Field offset: 0x10
	private int startIndex; //Field offset: 0x18
	private int curIndex; //Field offset: 0x1C
	private int endIndex; //Field offset: 0x20
	private int bits; //Field offset: 0x24
	private int bitsFilled; //Field offset: 0x28

	internal override int DecodedCount
	{
		 get { } //Length: 12
	}

	internal override bool IsFull
	{
		 get { } //Length: 16
	}

	private static Base64Decoder() { }

	public Base64Decoder() { }

	private static byte[] ConstructMapBase64() { }

	internal override int Decode(char[] chars, int startPos, int len) { }

	internal override int Decode(string str, int startPos, int len) { }

	private void Decode(char* pChars, char* pCharsEndPos, byte* pBytes, byte* pBytesEndPos, out int charsDecoded, out int bytesDecoded) { }

	internal override int get_DecodedCount() { }

	internal override bool get_IsFull() { }

	internal override void Reset() { }

	internal override void SetNextOutputBuffer(Array buffer, int index, int count) { }

}

