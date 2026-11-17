namespace System.Xml;

public class XmlNamedNodeMap : Action<DeleteFacebookInstantGamesResponse>
{
	private class SingleObjectEnumerator : T
	{
		private object loneValue; //Field offset: 0x10
		private int position; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 72
		}

		public SingleObjectEnumerator(object value) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	internal XmlNode parent; //Field offset: 0x10
	internal SmallXmlNodeList nodes; //Field offset: 0x18

	public virtual int Count
	{
		 get { } //Length: 8
	}

	internal XmlNamedNodeMap(XmlNode parent) { }

	internal virtual XmlNode AddNode(XmlNode node) { }

	internal virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc) { }

	internal int FindNodeOffset(string name) { }

	internal int FindNodeOffset(string localName, string namespaceURI) { }

	public virtual int get_Count() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual XmlNode GetNamedItem(string name) { }

	internal virtual XmlNode InsertNodeAt(int i, XmlNode node) { }

	internal virtual XmlNode RemoveNodeAt(int i) { }

	internal XmlNode ReplaceNodeAt(int i, XmlNode node) { }

	public virtual XmlNode SetNamedItem(XmlNode node) { }

}

