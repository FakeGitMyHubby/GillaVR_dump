namespace Liv.NativeGalleryBridge;

public class PermissionCallbackAndroid : AndroidJavaProxy
{
	private object threadLock; //Field offset: 0x20
	[CompilerGenerated]
	private int <Result>k__BackingField; //Field offset: 0x28

	public int Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PermissionCallbackAndroid(object threadLock) { }

	[CompilerGenerated]
	public int get_Result() { }

	[Preserve]
	public void OnPermissionResult(int result) { }

	[CompilerGenerated]
	private void set_Result(int value) { }

}

