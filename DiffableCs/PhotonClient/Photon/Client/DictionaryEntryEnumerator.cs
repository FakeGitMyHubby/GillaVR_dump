namespace Photon.Client;

public struct DictionaryEntryEnumerator : IEnumerable<KeyValuePair<string, JToken>>, T, IEnumerable<KeyValuePair<string, object>>
{
	private Enumerator<object, object> enumerator; //Field offset: 0x0

	public DictionaryEntry Current
	{
		 get { } //Length: 112
	}

	public object Key
	{
		 get { } //Length: 72
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 148
	}

	public object Value
	{
		 get { } //Length: 72
	}

	public DictionaryEntryEnumerator(Enumerator<object, object> original) { }

	public void Dispose() { }

	public DictionaryEntry get_Current() { }

	public object get_Key() { }

	public object get_Value() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

