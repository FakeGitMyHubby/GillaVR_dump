namespace Liv.NativeGalleryBridge;

public class PermissionCallbackAndroid : AndroidJavaProxy
{
	private object threadLock; //Field offset: 0x20
	private int <Result>k__BackingField; //Field offset: 0x28

	public int Result
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public PermissionCallbackAndroid(object threadLock) { }

	public int get_Result() { }

	public void OnPermissionResult(int result) { }

	private void set_Result(int value) { }

}

