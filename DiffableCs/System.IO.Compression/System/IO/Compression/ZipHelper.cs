namespace System.IO.Compression;

internal static class ZipHelper
{
	private static readonly DateTime s_invalidDateIndicator; //Field offset: 0x0

	private static ZipHelper() { }

	internal static void AdvanceToPosition(Stream stream, long position) { }

	internal static uint DateTimeToDosTime(DateTime dateTime) { }

	internal static DateTime DosTimeToDateTime(uint dateTime) { }

	internal static void ReadBytes(Stream stream, byte[] buffer, int bytesToRead) { }

	internal static bool RequiresUnicode(string test) { }

	private static bool SeekBackwardsAndRead(Stream stream, byte[] buffer, out int bufferPointer) { }

	internal static bool SeekBackwardsToSignature(Stream stream, uint signatureToFind) { }

}

