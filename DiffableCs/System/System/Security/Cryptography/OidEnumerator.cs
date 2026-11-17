namespace System.Security.Cryptography;

public sealed class OidEnumerator : T
{
	private readonly OidCollection _oids; //Field offset: 0x10
	private int _current; //Field offset: 0x18

	public Oid Current
	{
		 get { } //Length: 28
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 4
	}

	internal OidEnumerator(OidCollection oids) { }

	public Oid get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

