namespace UnityEngine.Networking;

public class UploadHandler : PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest>
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(UnityWebRequest unityWebRequest) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public string contentType
	{
		 set { } //Length: 12
	}

	internal UploadHandler() { }

	public virtual void Dispose() { }

	protected override void Finalize() { }

	private void InternalSetContentType(string newContentType) { }

	private static void InternalSetContentType_Injected(nint _unity_self, ref ManagedSpanWrapper newContentType) { }

	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

	public void set_contentType(string value) { }

	internal virtual void SetContentType(string newContentType) { }

}

