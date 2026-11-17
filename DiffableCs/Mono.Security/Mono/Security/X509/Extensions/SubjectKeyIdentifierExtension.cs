namespace Mono.Security.X509.Extensions;

public class SubjectKeyIdentifierExtension : X509Extension
{
	private byte[] ski; //Field offset: 0x28

	public byte[] Identifier
	{
		 get { } //Length: 116
	}

	public override string Name
	{
		 get { } //Length: 64
	}

	public SubjectKeyIdentifierExtension(X509Extension extension) { }

	protected override void Decode() { }

	protected override void Encode() { }

	public byte[] get_Identifier() { }

	public override string get_Name() { }

	public override string ToString() { }

}

