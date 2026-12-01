namespace System.IO.Compression;

internal struct Zip64ExtraField
{
	private ushort _size; //Field offset: 0x0
	private Nullable<long> _uncompressedSize; //Field offset: 0x8
	private Nullable<long> _compressedSize; //Field offset: 0x18
	private Nullable<long> _localHeaderOffset; //Field offset: 0x28
	private Nullable<int> _startDiskNumber; //Field offset: 0x38

	public Nullable<long> CompressedSize
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public Nullable<long> LocalHeaderOffset
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public Nullable<int> StartDiskNumber
	{
		 get { } //Length: 8
	}

	public ushort TotalSize
	{
		 get { } //Length: 12
	}

	public Nullable<long> UncompressedSize
	{
		 get { } //Length: 12
		 set { } //Length: 8
	}

	public Nullable<long> get_CompressedSize() { }

	public Nullable<long> get_LocalHeaderOffset() { }

	public Nullable<int> get_StartDiskNumber() { }

	public ushort get_TotalSize() { }

	public Nullable<long> get_UncompressedSize() { }

	public static Zip64ExtraField GetAndRemoveZip64Block(List<ZipGenericExtraField> extraFields, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber) { }

	public static Zip64ExtraField GetJustZip64Block(Stream extraFieldStream, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber) { }

	public static void RemoveZip64Blocks(List<ZipGenericExtraField> extraFields) { }

	public void set_CompressedSize(Nullable<long> value) { }

	public void set_LocalHeaderOffset(Nullable<long> value) { }

	public void set_UncompressedSize(Nullable<long> value) { }

	private static bool TryGetZip64BlockFromGenericExtraField(ZipGenericExtraField extraField, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber, out Zip64ExtraField zip64Block) { }

	private void UpdateSize() { }

	public void WriteBlock(Stream stream) { }

}

