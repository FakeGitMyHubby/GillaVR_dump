namespace Newtonsoft.Json.Linq;

public struct JEnumerable`1 : KeyValue<K, V>, T, KeyValue<object, object>, T
{
	public static readonly JEnumerable<T> Empty; //Field offset: 0x0
	private readonly IEnumerable<T> _enumerable; //Field offset: 0x0

	public IJEnumerable<JToken> Item
	{
		 get { } //Length: 224
	}

	private static JEnumerable`1() { }

	public JEnumerable`1(IEnumerable<T> enumerable) { }

	public bool Equals(JEnumerable<T> other) { }

	public override bool Equals(object obj) { }

	public IJEnumerable<JToken> get_Item(object key) { }

	public IEnumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

