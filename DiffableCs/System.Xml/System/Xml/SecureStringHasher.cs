namespace System.Xml;

internal class SecureStringHasher : IList<SharedVertex>
{
	private enum State : int
	{
		None = null,
		InReadContent = null,
		InReadElementContent = null,
	}

	private static HashCodeOfStringDelegate hashCodeDelegate; //Field offset: 0x0
	private int hashCodeRandomizer; //Field offset: 0x10

	public SecureStringHasher() { }

	public bool Equals(string x, string y) { }

	public int GetHashCode(string key) { }

	private static HashCodeOfStringDelegate GetHashCodeDelegate() { }

	private static int GetHashCodeOfString(string key, int sLen, long additionalEntropy) { }

}

