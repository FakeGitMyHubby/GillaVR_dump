namespace System.Security.Cryptography.X509Certificates;

public class X509Extension : AsnEncodedData
{
	private bool _critical; //Field offset: 0x20

	public bool Critical
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected X509Extension() { }

	public X509Extension(string oid, byte[] rawData, bool critical) { }

	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	internal string FormatUnkownData(byte[] data) { }

	public bool get_Critical() { }

	public void set_Critical(bool value) { }

}

