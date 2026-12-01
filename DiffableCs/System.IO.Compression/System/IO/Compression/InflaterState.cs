namespace System.IO.Compression;

internal enum InflaterState : int
{
	ReadingHeader = null,
	ReadingBFinal = null,
	ReadingBType = null,
	ReadingNumLitCodes = null,
	ReadingNumDistCodes = null,
	ReadingNumCodeLengthCodes = null,
	ReadingCodeLengthCodes = null,
	ReadingTreeCodesBefore = null,
	ReadingTreeCodesAfter = null,
	DecodeTop = null,
	HaveInitialLength = null,
	HaveFullLength = null,
	HaveDistCode = null,
	UncompressedAligning = null,
	UncompressedByte1 = null,
	UncompressedByte2 = null,
	UncompressedByte3 = null,
	UncompressedByte4 = null,
	DecodingUncompressed = null,
	StartReadingFooter = null,
	ReadingFooter = null,
	VerifyingFooter = null,
	Done = null,
}

