namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ExtensionEnumerator : IEqualityComparer<JToken>
{
	private IEnumerator enumerator; //Field offset: 0x10

	public X509Extension Current
	{
		 get { } //Length: 240
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 164
	}

	internal X509ExtensionEnumerator(ArrayList list) { }

	public X509Extension get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

