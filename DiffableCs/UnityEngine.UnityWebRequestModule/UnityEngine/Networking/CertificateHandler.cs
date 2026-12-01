namespace UnityEngine.Networking;

public class CertificateHandler
{
	internal nint m_Ptr; //Field offset: 0x10

	public void Dispose() { }

	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

	protected virtual bool ValidateCertificate(byte[] certificateData) { }

	internal bool ValidateCertificateNative(byte[] certificateData) { }

}

