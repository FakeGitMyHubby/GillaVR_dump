namespace System.Collections.Specialized;

public class ListDictionary : IEquatable<T>, T, IEquatable<T>
{
	private class NodeEnumerator : T, IEquatable<T>
	{
		private ListDictionary _list; //Field offset: 0x10
		private DictionaryNode _current; //Field offset: 0x18
		private int _version; //Field offset: 0x20
		private bool _start; //Field offset: 0x24

		public object Current
		{
			 get { } //Length: 100
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 124
		}

		public object Key
		{
			 get { } //Length: 92
		}

		public object Value
		{
			 get { } //Length: 92
		}

		public NodeEnumerator(ListDictionary list) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class NodeKeyValueCollection : IEquatable<T>, T
	{
		internal sealed class DesignerOptionConverter : TypeConverter
		{
			private sealed class WrappedPropertyDescriptor : PropertyDescriptor
			{
				private object target; //Field offset: 0x88
				private PropertyDescriptor property; //Field offset: 0x90

				public override AttributeCollection Attributes
				{
					 get { } //Length: 28
				}

				public override Type ComponentType
				{
					 get { } //Length: 32
				}

				public override bool IsReadOnly
				{
					 get { } //Length: 32
				}

				public override Type PropertyType
				{
					 get { } //Length: 32
				}

				internal WrappedPropertyDescriptor(PropertyDescriptor property, object target) { }

				public override bool CanResetValue(object component) { }

				public override AttributeCollection get_Attributes() { }

				public override Type get_ComponentType() { }

				public override bool get_IsReadOnly() { }

				public override Type get_PropertyType() { }

				public override object GetValue(object component) { }

				public override void ResetValue(object component) { }

				public override void SetValue(object component, object value) { }

				public override bool ShouldSerializeValue(object component) { }

			}


			public DesignerOptionConverter() { }

			public override object ConvertTo(ITypeDescriptorContext cxt, CultureInfo culture, object value, Type destinationType) { }

			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext cxt, object value, Attribute[] attributes) { }

			public override bool GetPropertiesSupported(ITypeDescriptorContext cxt) { }

		}

		private ListDictionary _list; //Field offset: 0x10
		private bool _isKeys; //Field offset: 0x18

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 56
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 20
		}

		public NodeKeyValueCollection(ListDictionary list, bool isKeys) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private class NodeKeyValueEnumerator : T
	{
		private ListDictionary _list; //Field offset: 0x10
		private DictionaryNode _current; //Field offset: 0x18
		private int _version; //Field offset: 0x20
		private bool _isKeys; //Field offset: 0x24
		private bool _start; //Field offset: 0x25

		public object Current
		{
			 get { } //Length: 112
		}

		public NodeKeyValueEnumerator(ListDictionary list, bool isKeys) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private DictionaryNode head; //Field offset: 0x10
	private int version; //Field offset: 0x18
	private int count; //Field offset: 0x1C
	private readonly IComparer comparer; //Field offset: 0x20
	private object _syncRoot; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsFixedSize
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 348
		 set { } //Length: 512
	}

	public ICollection Keys
	{
		 get { } //Length: 112
	}

	public object SyncRoot
	{
		 get { } //Length: 116
	}

	public ICollection Values
	{
		 get { } //Length: 108
	}

	public ListDictionary() { }

	public ListDictionary(IComparer comparer) { }

	public void Add(object key, object value) { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

