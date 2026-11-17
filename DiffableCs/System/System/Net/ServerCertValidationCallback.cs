namespace System.Net;

internal class ServerCertValidationCallback
{
	internal static class SecureStringHelper
	{

		internal static SecureString CreateSecureString(string plainString) { }

		internal static string CreateString(SecureString secureString) { }

	}

	private readonly RemoteCertificateValidationCallback m_ValidationCallback; //Field offset: 0x10
	private readonly ExecutionContext m_Context; //Field offset: 0x18

	internal RemoteCertificateValidationCallback ValidationCallback
	{
		 get { } //Length: 8
	}

	internal ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback) { }

	internal void Callback(object state) { }

	internal RemoteCertificateValidationCallback get_ValidationCallback() { }

	internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

}

