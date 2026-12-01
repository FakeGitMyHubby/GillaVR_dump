namespace Fusion;

public interface INetworkDictionary : IReadOnlyDictionary<TKey, TValue>
{

	public void Add(object item) { }

}

