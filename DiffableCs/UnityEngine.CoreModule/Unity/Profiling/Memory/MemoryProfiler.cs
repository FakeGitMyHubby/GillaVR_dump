namespace Unity.Profiling.Memory;

[NativeHeader("Runtime/Profiler/Runtime/MemorySnapshotManager.h")]
public static class MemoryProfiler
{
	[CompilerGenerated]
	private static Action<string, bool> m_SnapshotFinished; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<MemorySnapshotMetadata> CreatingMetadata; //Field offset: 0x10

	[RequiredByNativeCode]
	private static void FinalizeSnapshot(string path, bool result) { }

	[RequiredByNativeCode]
	private static byte[] PrepareMetadata() { }

	[RequiredByNativeCode]
	private static void SaveScreenshotToDisk(string path, bool result, nint pixelsPtr, int pixelsCount, TextureFormat format, int width, int height) { }

	internal static int WriteIntToByteArray(byte[] array, int offset, int value) { }

	internal static int WriteStringToByteArray(byte[] array, int offset, string value) { }

}

