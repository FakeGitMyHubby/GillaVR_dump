namespace System.Resources;

public interface IResourceReader : IElementReaderWriter<T>, T
{

	public void Close() { }

	public IDictionaryEnumerator GetEnumerator() { }

}

