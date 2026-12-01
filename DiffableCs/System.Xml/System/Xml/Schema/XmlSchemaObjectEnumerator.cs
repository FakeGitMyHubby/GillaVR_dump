namespace System.Xml.Schema;

public class XmlSchemaObjectEnumerator : INativeList<T>
{
	private IEnumerator enumerator; //Field offset: 0x10

	public XmlSchemaObject Current
	{
		 get { } //Length: 240
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 164
	}

	internal XmlSchemaObjectEnumerator(IEnumerator enumerator) { }

	public XmlSchemaObject get_Current() { }

	public bool MoveNext() { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

