namespace System.Runtime.Serialization;

internal static class SerializationEventsCache
{
	private class DictionaryEnumerator : IDictionary<object, object>, T
	{
		private MessageDictionary _methodDictionary; //Field offset: 0x10
		private IDictionaryEnumerator _hashtableEnum; //Field offset: 0x18
		private int _posMethod; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 100
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 360
		}

		public object Key
		{
			 get { } //Length: 4
		}

		public object Value
		{
			 get { } //Length: 20
		}

		public DictionaryEnumerator(MessageDictionary methodDictionary) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private static readonly ConcurrentDictionary<Type, SerializationEvents> s_cache; //Field offset: 0x0

	private static SerializationEventsCache() { }

	internal static SerializationEvents GetSerializationEventsForType(Type t) { }

}

