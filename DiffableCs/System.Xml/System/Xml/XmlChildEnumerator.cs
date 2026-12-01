namespace System.Xml;

internal sealed class XmlChildEnumerator : IMapFn<EventModifiers>
{
	internal XmlNode container; //Field offset: 0x10
	internal XmlNode child; //Field offset: 0x18
	internal bool isFirst; //Field offset: 0x20

	internal XmlNode Current
	{
		 get { } //Length: 108
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 4
	}

	internal XmlChildEnumerator(XmlNode container) { }

	internal XmlNode get_Current() { }

	internal bool MoveNext() { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

