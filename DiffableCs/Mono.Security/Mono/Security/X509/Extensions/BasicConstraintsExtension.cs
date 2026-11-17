namespace Mono.Security.X509.Extensions;

public class BasicConstraintsExtension : X509Extension
{
	private bool cA; //Field offset: 0x28
	private int pathLenConstraint; //Field offset: 0x2C

	public bool CertificateAuthority
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 64
	}

	public BasicConstraintsExtension(X509Extension extension) { }

	protected override void Decode() { }

	protected override void Encode() { }

	public bool get_CertificateAuthority() { }

	public override string get_Name() { }

	public override string ToString() { }

}

