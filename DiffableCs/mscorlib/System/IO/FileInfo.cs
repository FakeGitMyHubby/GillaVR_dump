namespace System.IO;

public sealed class FileInfo : FileSystemInfo
{

	public long Length
	{
		 get { } //Length: 128
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	private FileInfo() { }

	public FileInfo(string fileName) { }

	internal FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = null) { }

	private FileInfo(SerializationInfo info, StreamingContext context) { }

	public StreamWriter AppendText() { }

	public StreamWriter CreateText() { }

	public long get_Length() { }

	public override string get_Name() { }

}

