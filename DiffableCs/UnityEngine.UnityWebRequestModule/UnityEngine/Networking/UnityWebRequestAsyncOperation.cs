namespace UnityEngine.Networking;

[NativeHeader("UnityWebRequestScriptingClasses.h")]
[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequestAsyncOperation.h")]
[UsedByNativeCode]
public class UnityWebRequestAsyncOperation : AsyncOperation
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(DownloadHandler handler) { }

	}

	[CompilerGenerated]
	private UnityWebRequest <webRequest>k__BackingField; //Field offset: 0x20

	internal UnityWebRequest webRequest
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private UnityWebRequestAsyncOperation(nint ptr) { }

	[CompilerGenerated]
	internal void set_webRequest(UnityWebRequest value) { }

}

