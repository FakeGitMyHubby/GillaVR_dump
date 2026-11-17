namespace Photon.Voice;

public class ArrayPoolSet`1 : IEnumerator<ValueTuple<NetworkObject, NetworkObjectHeaderPtr>>, T
{
	private Dictionary<int, ArrayPool<T>> pools; //Field offset: 0x0
	private int capacity; //Field offset: 0x0
	private string name; //Field offset: 0x0
	private int defaultInfo; //Field offset: 0x0
	private int setSize; //Field offset: 0x0

	public ArrayPoolSet`1(int capacity, string name, int defaultInfo, int setSize) { }

	public void Dispose() { }

	public bool Free(T[] obj) { }

	public bool Free(T[] obj, int info) { }

	public T[] New() { }

	public T[] New(int info) { }

}

