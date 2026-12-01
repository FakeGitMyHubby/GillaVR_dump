namespace Unity.Profiling.Memory;

public static class MemoryProfiler
{
	private static Action<string, bool> m_SnapshotFinished; //Field offset: 0x0
	private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk; //Field offset: 0x8
	private static Action<MemorySnapshotMetadata> CreatingMetadata; //Field offset: 0x10

	private static void FinalizeSnapshot(string path, bool result) { }

	private static byte[] PrepareMetadata() { }

	private static void SaveScreenshotToDisk(string path, bool result, nint pixelsPtr, int pixelsCount, TextureFormat format, int width, int height) { }

	internal static int WriteIntToByteArray(byte[] array, int offset, int value) { }

	internal static int WriteStringToByteArray(byte[] array, int offset, string value) { }

}

