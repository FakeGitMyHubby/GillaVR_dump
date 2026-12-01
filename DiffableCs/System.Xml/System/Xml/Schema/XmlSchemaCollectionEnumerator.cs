namespace System.Xml.Schema;

public sealed class XmlSchemaCollectionEnumerator : INativeList<T>
{
	private IDictionaryEnumerator enumerator; //Field offset: 0x10

	public XmlSchema Current
	{
		 get { } //Length: 216
	}

	internal XmlSchemaCollectionNode CurrentNode
	{
		 get { } //Length: 212
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 4
	}

	internal XmlSchemaCollectionEnumerator(Hashtable collection) { }

	public XmlSchema get_Current() { }

	internal XmlSchemaCollectionNode get_CurrentNode() { }

	public bool MoveNext() { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

