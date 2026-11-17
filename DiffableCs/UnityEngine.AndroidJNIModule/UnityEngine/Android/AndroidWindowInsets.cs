namespace UnityEngine.Android;

[NativeHeader("Modules/AndroidJNI/Public/AndroidWindowInsets.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AndroidWindowInsets", 2)]
public class AndroidWindowInsets
{
	private nint m_NativeHandle; //Field offset: 0x10

	[RequiredByNativeCode(GenerateProxy = True)]
	private static int[] GetSupportedInsets() { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private void SetNativeHandle(nint ptr) { }

}

