namespace Liv.NativeGalleryBridge;

public static class NativeGallery
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public TaskCompletionSource<Permission> tcs; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <RequestPermissionAsync>b__0(Permission permission) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public string existingMediaPath; //Field offset: 0x10
		public string path; //Field offset: 0x18

		public <>c__DisplayClass28_0() { }

		internal void <SaveToGallery>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public PermissionCallbackAsyncAndroid <>4__this; //Field offset: 0x10
		public int result; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <OnPermissionResult>b__0() { }

	}

	[CompilerGenerated]
	private struct <SaveImageToGallery>d__25 : IEquatable<NetConnectionId>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Permission> <>t__builder; //Field offset: 0x8
		public string existingMediaPath; //Field offset: 0x20
		public string album; //Field offset: 0x28
		public string filename; //Field offset: 0x30
		public MediaSaveCallback callback; //Field offset: 0x38
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveToGallery>d__27 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Permission> <>t__builder; //Field offset: 0x8
		public MediaType mediaType; //Field offset: 0x20
		public byte[] mediaBytes; //Field offset: 0x28
		public string album; //Field offset: 0x30
		public string filename; //Field offset: 0x38
		public MediaSaveCallback callback; //Field offset: 0x40
		private Permission <result>5__2; //Field offset: 0x48
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x50
		private string <path>5__3; //Field offset: 0x58
		private FileStream <fileStream>5__4; //Field offset: 0x60
		private TaskAwaiter <>u__2; //Field offset: 0x68

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveToGallery>d__28 : IEquatable<NetworkBehaviourId>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Permission> <>t__builder; //Field offset: 0x8
		public string existingMediaPath; //Field offset: 0x20
		public MediaType mediaType; //Field offset: 0x28
		private <>c__DisplayClass28_0 <>8__1; //Field offset: 0x30
		public string album; //Field offset: 0x38
		public string filename; //Field offset: 0x40
		public MediaSaveCallback callback; //Field offset: 0x48
		private Permission <result>5__2; //Field offset: 0x50
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x58
		private TaskAwaiter <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveVideoToGallery>d__23 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Permission> <>t__builder; //Field offset: 0x8
		public byte[] mediaBytes; //Field offset: 0x20
		public string album; //Field offset: 0x28
		public string filename; //Field offset: 0x30
		public MediaSaveCallback callback; //Field offset: 0x38
		private TaskAwaiter<Permission> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public delegate MediaPickCallback
	{

		public MediaPickCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string path, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string path) { }

	}

	public delegate MediaSaveCallback
	{

		public MediaSaveCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(bool success, string path, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(bool success, string path) { }

	}

	[Flags]
	public enum MediaType : int
	{
		Video = null,
		Image = null,
	}

	public enum Permission : int
	{
		Denied = null,
		Granted = null,
		ShouldAsk = null,
	}

	public delegate PermissionCallback
	{

		public PermissionCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Permission permission, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(Permission permission) { }

	}

	public enum PermissionType : int
	{
		Read = null,
		Write = null,
	}

	private class SaveMediaCallback : AndroidJavaProxy
	{
		private MediaSaveCallback _mediaSaveCallback; //Field offset: 0x20

		public SaveMediaCallback(MediaSaveCallback mediaSaveCallback) { }

		private void onMediaSaved(bool success, string path) { }

	}

	private static AndroidJavaClass m_ajc; //Field offset: 0x0
	private const bool PermissionFreeMode = null; //Field offset: 0x0
	private static AndroidJavaObject _context; //Field offset: 0x8
	private static string _temporaryImagePath; //Field offset: 0x10
	private static string _selectedMediaPath; //Field offset: 0x18

	private static AndroidJavaClass AJC
	{
		 get { } //Length: 180
	}

	private static AndroidJavaObject Context
	{
		 get { } //Length: 508
	}

	private static string SelectedMediaPath
	{
		 get { } //Length: 252
	}

	public static Permission CheckPermission(PermissionType permissionType, MediaType mediaTypes) { }

	private static AndroidJavaClass get_AJC() { }

	private static AndroidJavaObject get_Context() { }

	private static string get_SelectedMediaPath() { }

	public static string GetExternalStoragePublicDirectory() { }

	private static string GetTemporarySavePath(string filename) { }

	private static Permission ProcessPermission(Permission permission) { }

	public static Permission RequestPermission(PermissionType permissionType, MediaType mediaTypes) { }

	public static void RequestPermissionAsync(PermissionCallback callback, PermissionType permissionType, MediaType mediaTypes) { }

	public static Task<Permission> RequestPermissionAsync(PermissionType permissionType, MediaType mediaTypes) { }

	[AsyncStateMachine(typeof(<SaveImageToGallery>d__25))]
	public static Task<Permission> SaveImageToGallery(string existingMediaPath, string album, string filename, MediaSaveCallback callback = null) { }

	[AsyncStateMachine(typeof(<SaveToGallery>d__27))]
	private static Task<Permission> SaveToGallery(byte[] mediaBytes, string album, string filename, MediaType mediaType, MediaSaveCallback callback) { }

	[AsyncStateMachine(typeof(<SaveToGallery>d__28))]
	private static Task<Permission> SaveToGallery(string existingMediaPath, string album, string filename, MediaType mediaType, MediaSaveCallback callback) { }

	private static void SaveToGalleryInternal(string path, string album, MediaType mediaType, MediaSaveCallback callback) { }

	[AsyncStateMachine(typeof(<SaveVideoToGallery>d__23))]
	public static Task<Permission> SaveVideoToGallery(byte[] mediaBytes, string album, string filename, MediaSaveCallback callback = null) { }

	[AsyncStateMachine(typeof(<SaveVideoToGallery>d__24))]
	public static Task<Permission> SaveVideoToGallery(string existingMediaPath, string album, string filename, MediaSaveCallback callback = null) { }

}

