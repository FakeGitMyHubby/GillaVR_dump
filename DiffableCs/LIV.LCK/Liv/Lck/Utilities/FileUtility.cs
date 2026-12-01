namespace Liv.Lck.Utilities;

public static class FileUtility
{
	private struct <<CopyToGalleryLiv>g__WrappedMediaSaveCallback|0>d : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public <>c__DisplayClass3_0 <>4__this; //Field offset: 0x28
		public bool success; //Field offset: 0x30
		public string path; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class <>c__DisplayClass3_0
	{
		private struct <StopRecordingAsync>d__38 : List<Going>
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public LckRecorder <>4__this; //Field offset: 0x20
			private <>c__DisplayClass38_0 <>8__1; //Field offset: 0x28
			private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public Action<bool, string> callback; //Field offset: 0x10
		public string sourceFilePath; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <CopyToGalleryLiv>g__WrappedMediaSaveCallback|0(bool success, string path) { }

	}

	private sealed class <>c__DisplayClass3_1
	{
		public string destinationFilePath; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <CopyToGalleryLiv>b__1() { }

	}

	private sealed class <>c__DisplayClass8_0
	{
		public string folderPath; //Field offset: 0x10
		public string fileExtension; //Field offset: 0x18
		public bool sourceIsEcho; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <DeleteMatchingFilesAsync>b__0() { }

	}

	private struct <CopyToGalleryLiv>d__3 : List<Under>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<bool, string> callback; //Field offset: 0x20
		public string sourceFilePath; //Field offset: 0x28
		public string albumName; //Field offset: 0x30
		private <>c__DisplayClass3_0 <>8__1; //Field offset: 0x38
		private <>c__DisplayClass3_1 <>8__2; //Field offset: 0x40
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static Func<string, string, Action<bool, string>, Task> CopyToGalleryOverride; //Field offset: 0x0
	private const string EchoFileMarker = null; //Field offset: 0x0

	public static Task CopyToGallery(string sourceFilePath, string albumName, Action<bool, string> callback) { }

	public static Task CopyToGalleryLiv(string sourceFilePath, string albumName, Action<bool, string> callback) { }

	private static Task DeleteMatchingFilesAsync(string filePath) { }

	public static string GenerateEchoFilename(string extension) { }

	public static string GenerateFilename(string extension) { }

	private static bool IsEchoFile(string filePath) { }

	public static bool IsFileLocked(string filePath) { }

}

