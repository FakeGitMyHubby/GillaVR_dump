namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/CertificateHandler/CertificateHandlerScript.h")]
public class CertificateHandler
{
	internal nint m_Ptr; //Field offset: 0x10

	public void Dispose() { }

	[NativeMethod(IsThreadSafe = True)]
	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

	protected virtual bool ValidateCertificate(byte[] certificateData) { }

	[RequiredByNativeCode]
	internal bool ValidateCertificateNative(byte[] certificateData) { }

}

