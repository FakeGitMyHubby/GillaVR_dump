namespace System.Xml.Schema;

internal class ChameleonKey
{
	internal string targetNS; //Field offset: 0x10
	internal Uri chameleonLocation; //Field offset: 0x18
	internal XmlSchema originalSchema; //Field offset: 0x20
	private int hashCode; //Field offset: 0x28

	public ChameleonKey(string ns, XmlSchema originalSchema) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}

