namespace System.Security.Cryptography.X509Certificates;

public sealed class X509BasicConstraintsExtension : X509Extension
{
	internal const string oid = null; //Field offset: 0x0
	internal const string friendlyName = null; //Field offset: 0x0
	private bool _certificateAuthority; //Field offset: 0x21
	private bool _hasPathLengthConstraint; //Field offset: 0x22
	private int _pathLengthConstraint; //Field offset: 0x24
	private AsnDecodeStatus _status; //Field offset: 0x28

	public bool CertificateAuthority
	{
		 get { } //Length: 100
	}

	public bool HasPathLengthConstraint
	{
		 get { } //Length: 100
	}

	public int PathLengthConstraint
	{
		 get { } //Length: 100
	}

	public X509BasicConstraintsExtension() { }

	public X509BasicConstraintsExtension(AsnEncodedData encodedBasicConstraints, bool critical) { }

	public X509BasicConstraintsExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical) { }

	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	internal AsnDecodeStatus Decode(byte[] extension) { }

	internal byte[] Encode() { }

	public bool get_CertificateAuthority() { }

	public bool get_HasPathLengthConstraint() { }

	public int get_PathLengthConstraint() { }

	internal override string ToString(bool multiLine) { }

}

