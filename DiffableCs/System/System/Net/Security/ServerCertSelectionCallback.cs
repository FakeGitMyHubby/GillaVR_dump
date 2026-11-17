namespace System.Net.Security;

internal delegate ServerCertSelectionCallback
{

	public ServerCertSelectionCallback(object object, nint method) { }

	public virtual X509Certificate Invoke(string hostName) { }

}

