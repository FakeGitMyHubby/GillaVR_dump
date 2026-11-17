namespace Photon.Client.Encryption;

internal static class OakleyGroups
{
	public static readonly int Generator; //Field offset: 0x0
	public static readonly byte[] OakleyPrime768; //Field offset: 0x8
	public static readonly byte[] OakleyPrime1024; //Field offset: 0x10
	public static readonly byte[] OakleyPrime1536; //Field offset: 0x18

	private static OakleyGroups() { }

}

