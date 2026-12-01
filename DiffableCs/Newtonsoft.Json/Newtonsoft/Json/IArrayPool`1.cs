namespace Newtonsoft.Json;

public interface IArrayPool`1
{

	public T[] Rent(int minimumLength) { }

	public void Return(T[] array) { }

}

