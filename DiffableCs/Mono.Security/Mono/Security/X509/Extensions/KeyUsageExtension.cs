namespace Mono.Security.X509.Extensions;

public class KeyUsageExtension : X509Extension
{
	private int kubits; //Field offset: 0x28

	public override string Name
	{
		 get { } //Length: 64
	}

	public KeyUsageExtension(X509Extension extension) { }

	protected override void Decode() { }

	protected override void Encode() { }

	public override string get_Name() { }

	public bool Support(KeyUsages usage) { }

	public override string ToString() { }

}

