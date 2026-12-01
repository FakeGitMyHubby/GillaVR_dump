namespace UnityEngine.Networking;

public class DownloadHandler : PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest>
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CertificateHandler handler) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public byte[] data
	{
		 get { } //Length: 12
	}

	public string text
	{
		 get { } //Length: 12
	}

	internal DownloadHandler() { }

	protected virtual void CompleteContent() { }

	internal virtual void CompleteHeaders() { }

	private static void CompleteHeadersStatic(DownloadHandler handler) { }

	internal static void CreateNativeArrayForNativeData(ref NativeArray<byte> data, byte* bytes, int length) { }

	public virtual void Dispose() { }

	internal static void DisposeNativeArray(ref NativeArray<byte> data) { }

	protected override void Finalize() { }

	public byte[] get_data() { }

	public string get_text() { }

	private string GetContentType() { }

	private static void GetContentType_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	protected virtual byte[] GetData() { }

	protected virtual NativeArray<byte> GetNativeData() { }

	protected virtual float GetProgress() { }

	protected virtual string GetText() { }

	private Encoding GetTextEncoder() { }

	internal static byte* InternalGetByteArray(DownloadHandler dh, out int length) { }

	internal static byte[] InternalGetByteArray(DownloadHandler dh) { }

	private static byte* InternalGetByteArray_Injected(nint dh, out int length) { }

	internal static NativeArray<byte> InternalGetNativeArray(DownloadHandler dh, ref NativeArray<byte> nativeArray) { }

	protected virtual void ReceiveContentLength(int contentLength) { }

	protected virtual void ReceiveContentLengthHeader(ulong contentLength) { }

	protected virtual bool ReceiveData(byte[] data, int dataLength) { }

	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

}

