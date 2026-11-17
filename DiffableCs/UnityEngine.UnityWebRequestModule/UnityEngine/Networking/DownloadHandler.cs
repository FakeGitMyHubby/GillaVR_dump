namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandler.h")]
public class DownloadHandler : T
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CertificateHandler handler) { }

	}

	[VisibleToOtherModules]
	internal nint m_Ptr; //Field offset: 0x10

	public byte[] data
	{
		 get { } //Length: 12
	}

	public string text
	{
		 get { } //Length: 12
	}

	[VisibleToOtherModules]
	internal DownloadHandler() { }

	[RequiredByNativeCode]
	protected virtual void CompleteContent() { }

	internal virtual void CompleteHeaders() { }

	[RequiredByNativeCode]
	private static void CompleteHeadersStatic(DownloadHandler handler) { }

	internal static void CreateNativeArrayForNativeData(ref NativeArray<byte> data, byte* bytes, int length) { }

	public virtual void Dispose() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UnityWebRequestAudioModule", "UnityEngine.UnityWebRequestTextureModule"})]
	internal static void DisposeNativeArray(ref NativeArray<byte> data) { }

	protected override void Finalize() { }

	public byte[] get_data() { }

	public string get_text() { }

	private string GetContentType() { }

	private static void GetContentType_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	protected virtual byte[] GetData() { }

	protected virtual NativeArray<byte> GetNativeData() { }

	[RequiredByNativeCode]
	protected virtual float GetProgress() { }

	protected virtual string GetText() { }

	private Encoding GetTextEncoder() { }

	[NativeMethod(ThrowsException = True)]
	[VisibleToOtherModules]
	internal static byte* InternalGetByteArray(DownloadHandler dh, out int length) { }

	internal static byte[] InternalGetByteArray(DownloadHandler dh) { }

	private static byte* InternalGetByteArray_Injected(nint dh, out int length) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UnityWebRequestAudioModule", "UnityEngine.UnityWebRequestTextureModule"})]
	internal static NativeArray<byte> InternalGetNativeArray(DownloadHandler dh, ref NativeArray<byte> nativeArray) { }

	[Obsolete("Use ReceiveContentLengthHeader")]
	protected virtual void ReceiveContentLength(int contentLength) { }

	[RequiredByNativeCode]
	protected virtual void ReceiveContentLengthHeader(ulong contentLength) { }

	[RequiredByNativeCode]
	protected virtual bool ReceiveData(byte[] data, int dataLength) { }

	[NativeMethod(IsThreadSafe = True)]
	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

}

