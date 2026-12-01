namespace System.IO.Compression;

internal interface IFileFormatWriter
{

	public byte[] GetFooter() { }

	public byte[] GetHeader() { }

	public void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy) { }

}

