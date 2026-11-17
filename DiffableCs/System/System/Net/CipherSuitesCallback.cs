namespace System.Net;

[Obsolete("This API is no longer supported.")]
public delegate CipherSuitesCallback
{

	public CipherSuitesCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(SecurityProtocolType protocol, IEnumerable<string> allCiphers, AsyncCallback callback, object object) { }

	public virtual IEnumerable<string> EndInvoke(IAsyncResult result) { }

	public virtual IEnumerable<string> Invoke(SecurityProtocolType protocol, IEnumerable<string> allCiphers) { }

}

