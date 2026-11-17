namespace System.Security.Cryptography.X509Certificates;

public class X509Chain : T
{
	private X509ChainImpl impl; //Field offset: 0x10

	public X509ChainElementCollection ChainElements
	{
		 get { } //Length: 48
	}

	public X509ChainPolicy ChainPolicy
	{
		 get { } //Length: 48
	}

	internal X509ChainImpl Impl
	{
		 get { } //Length: 32
	}

	public X509Chain() { }

	public X509Chain(bool useMachineContext) { }

	internal X509Chain(X509ChainImpl impl) { }

	[MonoTODO("Mono's X509Chain is fully managed. All handles are invalid.")]
	public X509Chain(nint chainContext) { }

	[MonoTODO("Not totally RFC3280 compliant, but neither is MS implementation...")]
	public bool Build(X509Certificate2 certificate) { }

	public static X509Chain Create() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public X509ChainElementCollection get_ChainElements() { }

	public X509ChainPolicy get_ChainPolicy() { }

	internal X509ChainImpl get_Impl() { }

	public void Reset() { }

}

