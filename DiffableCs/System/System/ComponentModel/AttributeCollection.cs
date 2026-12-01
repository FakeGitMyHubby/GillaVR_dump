namespace System.ComponentModel;

public class AttributeCollection : T, IEqualityComparer<NetworkObjectGuid>
{
	private class ArrayPropertyDescriptor : SimplePropertyDescriptor
	{
		private readonly int _index; //Field offset: 0x98

		public ArrayPropertyDescriptor(Type arrayType, Type elementType, int index) { }

		public override object GetValue(object instance) { }

		public override void SetValue(object instance, object value) { }

	}

	public static readonly AttributeCollection Empty; //Field offset: 0x0
	private const int FOUND_TYPES_LIMIT = null; //Field offset: 0x0
	private static Hashtable s_defaultAttributes; //Field offset: 0x8
	private static readonly object s_internalSyncObject; //Field offset: 0x10
	private readonly Attribute[] _attributes; //Field offset: 0x10
	private AttributeEntry[] _foundAttributeTypes; //Field offset: 0x18
	private int _index; //Field offset: 0x20

	protected virtual Attribute[] Attributes
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 36
	}

	public virtual Attribute Item
	{
		 get { } //Length: 64
	}

	public virtual Attribute Item
	{
		 get { } //Length: 1292
	}

	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 36
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 8
	}

	private static AttributeCollection() { }

	public AttributeCollection(Attribute[] attributes) { }

	protected AttributeCollection() { }

	public bool Contains(Attribute attribute) { }

	public bool Contains(Attribute[] attributes) { }

	public void CopyTo(Array array, int index) { }

	public static AttributeCollection FromExisting(AttributeCollection existing, Attribute[] newAttributes) { }

	protected virtual Attribute[] get_Attributes() { }

	public int get_Count() { }

	public virtual Attribute get_Item(int index) { }

	public virtual Attribute get_Item(Type attributeType) { }

	protected Attribute GetDefaultAttribute(Type attributeType) { }

	public IEnumerator GetEnumerator() { }

	public bool Matches(Attribute[] attributes) { }

	public bool Matches(Attribute attribute) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

