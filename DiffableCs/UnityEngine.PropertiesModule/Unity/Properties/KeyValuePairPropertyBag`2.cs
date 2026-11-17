namespace Unity.Properties;

public class KeyValuePairPropertyBag`2 : IEqualityComparer<NetworkObjectGuid>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TKey <.cctor>b__7_0(ref KeyValuePair<TKey, TValue> container) { }

		internal TValue <.cctor>b__7_1(ref KeyValuePair<TKey, TValue> container) { }

	}

	[IsReadOnly]
	private struct Enumerable : IEqualityComparer<ConverterKey>, T
	{
		private class ListElementProperty : IEqualityComparer<TKey>
		{
			internal int m_Index; //Field offset: 0x0
			internal bool m_IsReadOnly; //Field offset: 0x0

			public int Index
			{
				 get { } //Length: 8
			}

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 32
			}

			public ListElementProperty() { }

			public int get_Index() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override TElement GetValue(ref TList container) { }

			public override void SetValue(ref TList container, TElement value) { }

		}

		private readonly TDictionary m_Dictionary; //Field offset: 0x0
		private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_Property; //Field offset: 0x0

		public Enumerable(TDictionary dictionary, KeyValuePairProperty<TDictionary, TKey, TValue> property) { }

		private IEnumerator<IProperty<TDictionary>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TDictionary>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private static readonly DelegateProperty<KeyValuePair<TKey, TValue>, TKey> s_KeyProperty; //Field offset: 0x0
	private static readonly DelegateProperty<KeyValuePair<TKey, TValue>, TValue> s_ValueProperty; //Field offset: 0x0

	private static KeyValuePairPropertyBag`2() { }

	public KeyValuePairPropertyBag`2() { }

	public override PropertyCollection<KeyValuePair<TKey, TValue>> GetProperties() { }

	public override PropertyCollection<KeyValuePair<TKey, TValue>> GetProperties(ref KeyValuePair<TKey, TValue> container) { }

	[IteratorStateMachine(typeof(<GetPropertiesEnumerable>d__4))]
	private static IEnumerable<IProperty<KeyValuePair<TKey, TValue>>> GetPropertiesEnumerable() { }

	public bool TryGetProperty(ref KeyValuePair<TKey, TValue> container, string name, out IProperty<KeyValuePair<TKey, TValue>> property) { }

}

