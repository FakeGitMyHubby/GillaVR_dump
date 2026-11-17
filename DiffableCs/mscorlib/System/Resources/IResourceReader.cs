namespace System.Resources;

public interface IResourceReader : T, T
{

	public void Close() { }

	public IDictionaryEnumerator GetEnumerator() { }

}

