namespace System.ComponentModel;

[DefaultMember("Item")]
public class PropertyDescriptorCollection : T, V, T, T3
{
	private class Site : T, T2, T
	{
		private string _name; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IComponent <Component>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IContainer <Container>k__BackingField; //Field offset: 0x20

		public IComponent Component
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public IContainer Container
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public bool DesignMode
		{
			 get { } //Length: 464
		}

		public string FullName
		{
			 get { } //Length: 256
		}

		public string Name
		{
			 get { } //Length: 8
			 set { } //Length: 200
		}

		internal Site(IComponent component, NestedContainer container, string name) { }

		[CompilerGenerated]
		public IComponent get_Component() { }

		[CompilerGenerated]
		public IContainer get_Container() { }

		public bool get_DesignMode() { }

		public string get_FullName() { }

		public string get_Name() { }

		public object GetService(Type service) { }

		public void set_Name(string value) { }

	}

	public static readonly PropertyDescriptorCollection Empty; //Field offset: 0x0
	private IDictionary _cachedFoundProperties; //Field offset: 0x10
	private bool _cachedIgnoreCase; //Field offset: 0x18
	private PropertyDescriptor[] _properties; //Field offset: 0x20
	private readonly string[] _namedSort; //Field offset: 0x28
	private readonly IComparer _comparer; //Field offset: 0x30
	private bool _propsOwned; //Field offset: 0x38
	private bool _needSort; //Field offset: 0x39
	private bool _readOnly; //Field offset: 0x3A
	private readonly object _internalSyncObject; //Field offset: 0x40
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x48

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual PropertyDescriptor Item
	{
		 get { } //Length: 132
	}

	public virtual PropertyDescriptor Item
	{
		 get { } //Length: 20
	}

	private int System.Collections.ICollection.Count
	{
		 get { } //Length: 8
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 52
		 set { } //Length: 912
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 212
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 216
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 8
	}

	private bool System.Collections.IList.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 16
		 set { } //Length: 464
	}

	private static PropertyDescriptorCollection() { }

	private PropertyDescriptorCollection(PropertyDescriptor[] properties, int propCount, string[] namedSort, IComparer comparer) { }

	public PropertyDescriptorCollection(PropertyDescriptor[] properties) { }

	public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly) { }

	public int Add(PropertyDescriptor value) { }

	public void Clear() { }

	public bool Contains(PropertyDescriptor value) { }

	public void CopyTo(Array array, int index) { }

	private void EnsurePropsOwned() { }

	private void EnsureSize(int sizeNeeded) { }

	public virtual PropertyDescriptor Find(string name, bool ignoreCase) { }

	[CompilerGenerated]
	public int get_Count() { }

	public virtual PropertyDescriptor get_Item(int index) { }

	public virtual PropertyDescriptor get_Item(string name) { }

	public virtual IEnumerator GetEnumerator() { }

	public int IndexOf(PropertyDescriptor value) { }

	public void Insert(int index, PropertyDescriptor value) { }

	protected void InternalSort(string[] names) { }

	protected void InternalSort(IComparer sorter) { }

	public void Remove(PropertyDescriptor value) { }

	public void RemoveAt(int index) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	public virtual PropertyDescriptorCollection Sort() { }

	public virtual PropertyDescriptorCollection Sort(string[] names) { }

	public virtual PropertyDescriptorCollection Sort(string[] names, IComparer comparer) { }

	public virtual PropertyDescriptorCollection Sort(IComparer comparer) { }

	private int System.Collections.ICollection.get_Count() { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private void System.Collections.IDictionary.Clear() { }

	private bool System.Collections.IDictionary.Contains(object key) { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	private object System.Collections.IDictionary.get_Item(object key) { }

	private ICollection System.Collections.IDictionary.get_Keys() { }

	private ICollection System.Collections.IDictionary.get_Values() { }

	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private void System.Collections.IDictionary.Remove(object key) { }

	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private bool System.Collections.IList.get_IsReadOnly() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}

