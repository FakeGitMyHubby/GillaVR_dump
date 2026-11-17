namespace Fusion;

public interface IElementReaderWriter`1
{

	public int GetElementHashCode(T element) { }

	public int GetElementWordCount() { }

	public T Read(byte* data, int index) { }

	public T ReadRef(byte* data, int index) { }

	public void Write(byte* data, int index, T element) { }

}

