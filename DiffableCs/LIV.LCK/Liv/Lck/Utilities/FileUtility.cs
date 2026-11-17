namespace Liv.Lck.Utilities;

public static class FileUtility
{
	private struct <<CopyToGallery>g__WrappedMediaSaveCallback|0>d : IElementReaderWriter<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public <>c__DisplayClass1_0 <>4__this; //Field offset: 0x28
		public bool success; //Field offset: 0x30
		public string path; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[CompilerGenerated]
		private struct <StopRecordingAsync>d__37 : T
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public LckRecorder <>4__this; //Field offset: 0x20
			private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Action<bool, string> callback; //Field offset: 0x10
		public string sourceFilePath; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		[AsyncStateMachine(typeof(<<CopyToGallery>g__WrappedMediaSaveCallback|0>d))]
		internal void <CopyToGallery>g__WrappedMediaSaveCallback|0(bool success, string path) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public string destinationFilePath; //Field offset: 0x10
		public <>c__DisplayClass1_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass1_1() { }

		internal void <CopyToGallery>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public string folderPath; //Field offset: 0x10
		public string fileExtension; //Field offset: 0x18
		public bool sourceIsEcho; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <DeleteMatchingFilesAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <CopyToGallery>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<bool, string> callback; //Field offset: 0x20
		public string sourceFilePath; //Field offset: 0x28
		public string albumName; //Field offset: 0x30
		private <>c__DisplayClass1_0 <>8__1; //Field offset: 0x38
		private <>c__DisplayClass1_1 <>8__2; //Field offset: 0x40
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string EchoFileMarker = null; //Field offset: 0x0

	[AsyncStateMachine(typeof(<CopyToGallery>d__1))]
	public static Task CopyToGallery(string sourceFilePath, string albumName, Action<bool, string> callback) { }

	[AsyncStateMachine(typeof(<DeleteMatchingFilesAsync>d__6))]
	private static Task DeleteMatchingFilesAsync(string filePath) { }

	public static string GenerateEchoFilename(string extension) { }

	public static string GenerateFilename(string extension) { }

	private static bool IsEchoFile(string filePath) { }

	public static bool IsFileLocked(string filePath) { }

}

