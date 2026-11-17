namespace System.Xml.Schema;

[DefaultMember("Item")]
public class XmlSchemaObjectCollection : CollectionBase
{
	private XmlSchemaObject parent; //Field offset: 0x18

	public virtual XmlSchemaObject Item
	{
		 get { } //Length: 256
		 set { } //Length: 200
	}

	public XmlSchemaObjectCollection() { }

	public int Add(XmlSchemaObject item) { }

	private void Add(XmlSchemaObjectCollection collToAdd) { }

	internal XmlSchemaObjectCollection Clone() { }

	public virtual XmlSchemaObject get_Item(int index) { }

	public XmlSchemaObjectEnumerator GetEnumerator() { }

	public void Insert(int index, XmlSchemaObject item) { }

	protected override void OnClear() { }

	protected override void OnInsert(int index, object item) { }

	protected override void OnRemove(int index, object item) { }

	protected override void OnSet(int index, object oldValue, object newValue) { }

	public void Remove(XmlSchemaObject item) { }

	public virtual void set_Item(int index, XmlSchemaObject value) { }

}

