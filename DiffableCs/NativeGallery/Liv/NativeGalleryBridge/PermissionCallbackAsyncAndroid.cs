namespace Liv.NativeGalleryBridge;

public class PermissionCallbackAsyncAndroid : AndroidJavaProxy
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private readonly PermissionCallback callback; //Field offset: 0x20
	private readonly NativeGalleryCallbackHelper _nativeGalleryCallbackHelper; //Field offset: 0x28

	public PermissionCallbackAsyncAndroid(PermissionCallback callback) { }

	[Preserve]
	public void OnPermissionResult(int result) { }

}

