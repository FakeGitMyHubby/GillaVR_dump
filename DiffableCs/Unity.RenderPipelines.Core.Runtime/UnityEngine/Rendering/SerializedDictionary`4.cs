namespace UnityEngine.Rendering;

public abstract class SerializedDictionary`4 : T
{
	private List<K> m_Keys; //Field offset: 0x0
	private List<V> m_Values; //Field offset: 0x0

	protected SerializedDictionary`4() { }

	public abstract K DeserializeKey(K serializedKey) { }

	public abstract V DeserializeValue(V serializedValue) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public abstract K SerializeKey(K key) { }

	public abstract V SerializeValue(V value) { }

}

