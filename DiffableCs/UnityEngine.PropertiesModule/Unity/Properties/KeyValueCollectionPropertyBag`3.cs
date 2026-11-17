namespace Unity.Properties;

public class KeyValueCollectionPropertyBag`3 : IEqualityComparer<DataRow>, T, IEqualityComparer<IDebugDisplaySettingsData>, T, IEqualityComparer<JToken>, T, IEqualityComparer<NetAddress>
{
	private class Enumerator : T, IEqualityComparer<ConversionRegistry>, T
	{
		private readonly TDictionary m_Dictionary; //Field offset: 0x0
		private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_Property; //Field offset: 0x0
		private readonly TKey m_Previous; //Field offset: 0x0
		private readonly List<TKey> m_Keys; //Field offset: 0x0
		private int m_Position; //Field offset: 0x0

		public IProperty<TDictionary> Current
		{
			 get { } //Length: 40
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 20
		}

		public Enumerator(TDictionary dictionary, KeyValuePairProperty<TDictionary, TKey, TValue> property) { }

		public void Dispose() { }

		public IProperty<TDictionary> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private class KeyValuePairProperty : IEqualityComparer<byte>
	{
		[CompilerGenerated]
		private TKey <Key>k__BackingField; //Field offset: 0x0

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public TKey Key
		{
			[CompilerGenerated]
			 get { } //Length: 64
			[CompilerGenerated]
			internal set { } //Length: 176
		}

		public override string Name
		{
			 get { } //Length: 276
		}

		public object ObjectKey
		{
			 get { } //Length: 160
		}

		public KeyValuePairProperty() { }

		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public TKey get_Key() { }

		public override string get_Name() { }

		public object get_ObjectKey() { }

		public override KeyValuePair<TKey, TValue> GetValue(ref TDictionary container) { }

		[CompilerGenerated]
		internal void set_Key(TKey value) { }

		public override void SetValue(ref TDictionary container, KeyValuePair<TKey, TValue> value) { }

	}

	private readonly KeyValuePairProperty<TDictionary, TKey, TValue> m_KeyValuePairProperty; //Field offset: 0x0

	public KeyValueCollectionPropertyBag`3() { }

	public override PropertyCollection<TDictionary> GetProperties() { }

	public override PropertyCollection<TDictionary> GetProperties(ref TDictionary container) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TDictionary>.Accept(ICollectionPropertyBagVisitor visitor, ref TDictionary container) { }

	private void Unity.Properties.IDictionaryPropertyBagAccept<TDictionary>.Accept(IDictionaryPropertyBagVisitor visitor, ref TDictionary container) { }

	private bool Unity.Properties.IKeyedProperties<TDictionary,System.Object>.TryGetProperty(ref TDictionary container, object key, out IProperty<TDictionary> property) { }

}

