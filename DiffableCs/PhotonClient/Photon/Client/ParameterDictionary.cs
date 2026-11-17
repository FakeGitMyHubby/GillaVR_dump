namespace Photon.Client;

[DebuggerDisplay("Parameter count: {Count}")]
[DefaultMember("Item")]
public class ParameterDictionary : IEnumerable<KeyValuePair<string, string>>, T
{
	public readonly NonAllocDictionary<byte, object> paramDict; //Field offset: 0x10
	public readonly StructWrapperPools wrapperPools; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 80
	}

	public object Item
	{
		 get { } //Length: 176
		 set { } //Length: 104
	}

	public ParameterDictionary() { }

	public ParameterDictionary(int capacity) { }

	public void Add(byte code, object value) { }

	public void Add(byte code, long value) { }

	public void Add(byte code, int value) { }

	public void Add(byte code, short value) { }

	public void Add(byte code, bool value) { }

	public void Add(byte code, PhotonHashtable value) { }

	public void Add(byte code, string value) { }

	public void Add(byte code, byte value) { }

	public void Clear() { }

	public bool ContainsKey(byte key) { }

	public T Get(byte key) { }

	public int get_Count() { }

	public object get_Item(byte key) { }

	public PairIterator<byte, object> GetEnumerator() { }

	public static NonAllocDictionary<byte, object> op_Implicit(ParameterDictionary value) { }

	public void set_Item(byte key, object value) { }

	private IEnumerator<KeyValuePair<byte, object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.Byte,System.Object>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public string ToStringFull(bool includeTypes = null) { }

	public object TryGetObject(byte key) { }

	public bool TryGetValue(byte key, out T value) { }

	public bool TryGetValue(byte key, out object value) { }

	public T Unwrap(byte key) { }

}

