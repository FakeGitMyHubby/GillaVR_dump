namespace System.IO.Compression;

public class ZipArchiveEntry
{
	private enum BitFlagValues : ushort
	{
		DataDescriptor = null,
		UnicodeFileName = null,
	}

	internal struct BufferState
	{
		internal readonly int _pos; //Field offset: 0x0
		internal readonly uint _bitBuf; //Field offset: 0x4
		internal readonly int _bitCount; //Field offset: 0x8

		internal BufferState(int pos, uint bitBuf, int bitCount) { }

	}

	internal enum CompressionMethodValues : ushort
	{
		Stored = null,
		Deflate = null,
		Deflate64 = null,
		BZip2 = null,
		LZMA = null,
	}

	private sealed class DirectToArchiveWriterStream : Stream
	{
		private long _position; //Field offset: 0x28
		private CheckSumAndSizeWriteStream _crcSizeStream; //Field offset: 0x30
		private bool _everWritten; //Field offset: 0x38
		private bool _isDisposed; //Field offset: 0x39
		private ZipArchiveEntry _entry; //Field offset: 0x40
		private bool _usedZip64inLH; //Field offset: 0x48
		private bool _canWrite; //Field offset: 0x49

		public override bool CanRead
		{
			 get { } //Length: 8
		}

		public override bool CanSeek
		{
			 get { } //Length: 8
		}

		public override bool CanWrite
		{
			 get { } //Length: 8
		}

		public override long Length
		{
			 get { } //Length: 80
		}

		public override long Position
		{
			 get { } //Length: 24
			 set { } //Length: 80
		}

		public DirectToArchiveWriterStream(CheckSumAndSizeWriteStream crcSizeStream, ZipArchiveEntry entry) { }

		protected override void Dispose(bool disposing) { }

		public override void Flush() { }

		public override bool get_CanRead() { }

		public override bool get_CanSeek() { }

		public override bool get_CanWrite() { }

		public override long get_Length() { }

		public override long get_Position() { }

		public override int Read(byte[] buffer, int offset, int count) { }

		public override long Seek(long offset, SeekOrigin origin) { }

		public override void set_Position(long value) { }

		public override void SetLength(long value) { }

		private void ThrowIfDisposed() { }

		public override void Write(byte[] buffer, int offset, int count) { }

	}

	private static readonly bool s_allowLargeZipArchiveEntriesInUpdateMode; //Field offset: 0x0
	internal static readonly ZipVersionMadeByPlatform CurrentZipPlatform; //Field offset: 0x1
	private ZipArchive _archive; //Field offset: 0x10
	private readonly bool _originallyInArchive; //Field offset: 0x18
	private readonly int _diskNumberStart; //Field offset: 0x1C
	private readonly ZipVersionMadeByPlatform _versionMadeByPlatform; //Field offset: 0x20
	private ZipVersionNeededValues _versionMadeBySpecification; //Field offset: 0x22
	private ZipVersionNeededValues _versionToExtract; //Field offset: 0x24
	private BitFlagValues _generalPurposeBitFlag; //Field offset: 0x26
	private CompressionMethodValues _storedCompressionMethod; //Field offset: 0x28
	private DateTimeOffset _lastModified; //Field offset: 0x30
	private long _compressedSize; //Field offset: 0x40
	private long _uncompressedSize; //Field offset: 0x48
	private long _offsetOfLocalHeader; //Field offset: 0x50
	private Nullable<long> _storedOffsetOfCompressedData; //Field offset: 0x58
	private uint _crc32; //Field offset: 0x68
	private byte[][] _compressedBytes; //Field offset: 0x70
	private MemoryStream _storedUncompressedData; //Field offset: 0x78
	private bool _currentlyOpenForWrite; //Field offset: 0x80
	private bool _everOpenedForWrite; //Field offset: 0x81
	private Stream _outstandingWriteStream; //Field offset: 0x88
	private uint _externalFileAttr; //Field offset: 0x90
	private string _storedEntryName; //Field offset: 0x98
	private byte[] _storedEntryNameBytes; //Field offset: 0xA0
	private List<ZipGenericExtraField> _cdUnknownExtraFields; //Field offset: 0xA8
	private List<ZipGenericExtraField> _lhUnknownExtraFields; //Field offset: 0xB0
	private byte[] _fileComment; //Field offset: 0xB8
	private Nullable<CompressionLevel> _compressionLevel; //Field offset: 0xC0

	private CompressionMethodValues CompressionMethod
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public string FullName
	{
		 get { } //Length: 8
		private set { } //Length: 344
	}

	public long Length
	{
		 get { } //Length: 92
	}

	public string Name
	{
		 get { } //Length: 96
	}

	private long OffsetOfCompressedData
	{
		 get { } //Length: 320
	}

	private MemoryStream UncompressedData
	{
		 get { } //Length: 712
	}

	private static ZipArchiveEntry() { }

	internal ZipArchiveEntry(ZipArchive archive, ZipCentralDirectoryFileHeader cd) { }

	private void CloseStreams() { }

	private string DecodeEntryName(byte[] entryNameBytes) { }

	public void Delete() { }

	private byte[] EncodeEntryName(string entryName, out bool isUTF8) { }

	private CompressionMethodValues get_CompressionMethod() { }

	public string get_FullName() { }

	public long get_Length() { }

	public string get_Name() { }

	private long get_OffsetOfCompressedData() { }

	private MemoryStream get_UncompressedData() { }

	private CheckSumAndSizeWriteStream GetDataCompressor(Stream backingStream, bool leaveBackingStreamOpen, EventHandler onClose) { }

	private Stream GetDataDecompressor(Stream compressedStreamToRead) { }

	private static string GetFileName_Unix(string path) { }

	private static string GetFileName_Windows(string path) { }

	private bool IsOpenable(bool needToUncompress, bool needToLoadIntoMemory, out string message) { }

	internal bool LoadLocalHeaderExtraFieldAndCompressedBytesIfNeeded() { }

	public Stream Open() { }

	private Stream OpenInReadMode(bool checkOpenable) { }

	private Stream OpenInUpdateMode() { }

	private Stream OpenInWriteMode() { }

	internal static string ParseFileName(string path, ZipVersionMadeByPlatform madeByPlatform) { }

	private void set_CompressionMethod(CompressionMethodValues value) { }

	private void set_FullName(string value) { }

	private bool SizesTooLarge() { }

	private void ThrowIfInvalidArchive() { }

	internal void ThrowIfNotOpenable(bool needToUncompress, bool needToLoadIntoMemory) { }

	public override string ToString() { }

	private void UnloadStreams() { }

	private void VersionToExtractAtLeast(ZipVersionNeededValues value) { }

	internal void WriteAndFinishLocalEntry() { }

	internal void WriteCentralDirectoryFileHeader() { }

	private void WriteCrcAndSizesInLocalHeader(bool zip64HeaderUsed) { }

	private void WriteDataDescriptor() { }

	private bool WriteLocalFileHeader(bool isEmptyFile) { }

	private void WriteLocalFileHeaderAndDataIfNeeded() { }

}

