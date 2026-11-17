namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
public class UploadHandler : T
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(UnityWebRequest unityWebRequest) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	internal UploadHandler() { }

	public virtual void Dispose() { }

	protected override void Finalize() { }

	[NativeMethod(IsThreadSafe = True)]
	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

}

