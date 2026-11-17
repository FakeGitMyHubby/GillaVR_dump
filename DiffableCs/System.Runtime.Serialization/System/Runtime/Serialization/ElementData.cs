namespace System.Runtime.Serialization;

internal class ElementData
{
	public string localName; //Field offset: 0x10
	public string ns; //Field offset: 0x18
	public string prefix; //Field offset: 0x20
	public int attributeCount; //Field offset: 0x28
	public AttributeData[] attributes; //Field offset: 0x30
	public IDataNode dataNode; //Field offset: 0x38
	public int childElementIndex; //Field offset: 0x40

	public ElementData() { }

	public void AddAttribute(string prefix, string ns, string name, string value) { }

	private void GrowAttributesIfNeeded() { }

}

