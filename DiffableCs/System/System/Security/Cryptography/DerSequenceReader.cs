namespace System.Security.Cryptography;

internal class DerSequenceReader
{
	internal enum DerTag : byte
	{
		Boolean = null,
		Integer = null,
		BitString = null,
		OctetString = null,
		Null = null,
		ObjectIdentifier = null,
		UTF8String = null,
		Sequence = null,
		Set = null,
		PrintableString = null,
		T61String = null,
		IA5String = null,
		UTCTime = null,
		GeneralizedTime = null,
		BMPString = null,
	}

	private enum State : int
	{
		HaveId = null,
		IsLocal = null,
		IsNt = null,
		HaveProcessInfo = null,
		Exited = null,
		Associated = null,
		IsWin2k = null,
		HaveNtProcessInfo = null,
	}

	internal static DateTimeFormatInfo s_validityDateTimeFormatInfo; //Field offset: 0x0
	private static Encoding s_utf8EncodingWithExceptionFallback; //Field offset: 0x8
	private static Encoding s_latin1Encoding; //Field offset: 0x10
	private readonly byte[] _data; //Field offset: 0x10
	private readonly int _end; //Field offset: 0x18
	private int _position; //Field offset: 0x1C
	[CompilerGenerated]
	private int <ContentLength>k__BackingField; //Field offset: 0x20

	private int ContentLength
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool HasData
	{
		 get { } //Length: 16
	}

	internal DerSequenceReader(byte[] data) { }

	internal DerSequenceReader(byte[] data, int offset, int length) { }

	private DerSequenceReader(DerTag tagToEat, byte[] data, int offset, int length) { }

	private static void CheckTag(DerTag expected, byte[] data, int position) { }

	private int EatLength() { }

	private void EatTag(DerTag expected) { }

	internal bool get_HasData() { }

	internal byte PeekTag() { }

	internal byte[] ReadBitString() { }

	internal string ReadBMPString() { }

	internal bool ReadBoolean() { }

	private DerSequenceReader ReadCollectionWithTag(DerTag expected) { }

	private byte[] ReadContentAsBytes() { }

	internal DateTime ReadGeneralizedTime() { }

	internal string ReadIA5String() { }

	internal int ReadInteger() { }

	internal byte[] ReadIntegerBytes() { }

	internal byte[] ReadNextEncodedValue() { }

	internal byte[] ReadOctetString() { }

	internal string ReadOidAsString() { }

	internal string ReadPrintableString() { }

	internal DerSequenceReader ReadSequence() { }

	internal DerSequenceReader ReadSet() { }

	internal string ReadT61String() { }

	private DateTime ReadTime(DerTag timeTag, string formatString) { }

	internal DateTime ReadUtcTime() { }

	internal string ReadUtf8String() { }

	internal DateTime ReadX509Date() { }

	private static int ScanContentLength(byte[] data, int offset, int end, out int bytesConsumed) { }

	[CompilerGenerated]
	private void set_ContentLength(int value) { }

	internal void SkipValue() { }

	private static string TrimTrailingNulls(string value) { }

}

