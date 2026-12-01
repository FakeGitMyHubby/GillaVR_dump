namespace System.Xml;

internal sealed class XmlCanonicalWriter
{
	private struct Attribute
	{
		public int prefixOffset; //Field offset: 0x0
		public int prefixLength; //Field offset: 0x4
		public int localNameOffset; //Field offset: 0x8
		public int localNameLength; //Field offset: 0xC
		public int nsOffset; //Field offset: 0x10
		public int nsLength; //Field offset: 0x14
		public int offset; //Field offset: 0x18
		public int length; //Field offset: 0x1C

	}

	private class AttributeSorter : List<LigatureSubstitutionRecord>
	{
		private XmlCanonicalWriter writer; //Field offset: 0x10

		public AttributeSorter(XmlCanonicalWriter writer) { }

		public int Compare(object obj1, object obj2) { }

		public void Sort() { }

	}

	private struct Element
	{
		public int prefixOffset; //Field offset: 0x0
		public int prefixLength; //Field offset: 0x4
		public int localNameOffset; //Field offset: 0x8
		public int localNameLength; //Field offset: 0xC

	}

	private class IntArray
	{
		private int[] array; //Field offset: 0x10

		public int Item
		{
			 get { } //Length: 60
			 set { } //Length: 252
		}

		public IntArray(int size) { }

		public int get_Item(int index) { }

		public void set_Item(int index, int value) { }

	}

	private struct Scope
	{
		public int xmlnsAttributeCount; //Field offset: 0x0
		public int xmlnsOffset; //Field offset: 0x4

	}

	private static readonly bool[] isEscapedAttributeChar; //Field offset: 0x0
	private static readonly bool[] isEscapedElementChar; //Field offset: 0x8
	private XmlUTF8NodeWriter writer; //Field offset: 0x10
	private MemoryStream elementStream; //Field offset: 0x18
	private byte[] elementBuffer; //Field offset: 0x20
	private XmlUTF8NodeWriter elementWriter; //Field offset: 0x28
	private bool inStartElement; //Field offset: 0x30
	private int depth; //Field offset: 0x34
	private Scope[] scopes; //Field offset: 0x38
	private int xmlnsAttributeCount; //Field offset: 0x40
	private XmlnsAttribute[] xmlnsAttributes; //Field offset: 0x48
	private int attributeCount; //Field offset: 0x50
	private Attribute[] attributes; //Field offset: 0x58
	private Attribute attribute; //Field offset: 0x60
	private Element element; //Field offset: 0x80
	private byte[] xmlnsBuffer; //Field offset: 0x90
	private int xmlnsOffset; //Field offset: 0x98
	private bool includeComments; //Field offset: 0x9C
	private string[] inclusivePrefixes; //Field offset: 0xA0

	private static XmlCanonicalWriter() { }

	private void AddAttribute(ref Attribute attribute) { }

	private void AddXmlnsAttribute(ref XmlnsAttribute xmlnsAttribute) { }

	public void Close() { }

	private int Compare(byte[] buffer1, int offset1, int length1, byte[] buffer2, int offset2, int length2) { }

	private int Compare(byte[] buffer, int offset1, int length1, int offset2, int length2) { }

	private int Compare(ref Attribute attribute1, ref Attribute attribute2) { }

	private int Compare(ref XmlnsAttribute xmlnsAttribute1, ref XmlnsAttribute xmlnsAttribute2) { }

	private void EndElement() { }

	private void EnsureXmlnsBuffer(int byteCount) { }

	private bool Equals(byte[] buffer1, int offset1, int length1, byte[] buffer2, int offset2, int length2) { }

	public void Flush() { }

	private bool IsInclusivePrefix(ref XmlnsAttribute xmlnsAttribute) { }

	private void ResolvePrefix(int prefixOffset, int prefixLength, out int nsOffset, out int nsLength) { }

	private void ResolvePrefix(ref Attribute attribute) { }

	private void ResolvePrefixes() { }

	private void SortAttributes() { }

	private void StartElement() { }

	private void ThrowClosed() { }

	private void ThrowIfClosed() { }

	public void WriteCharEntity(int ch) { }

	public void WriteComment(string value) { }

	public void WriteDeclaration() { }

	public void WriteEndAttribute() { }

	public void WriteEndElement(string prefix, string localName) { }

	public void WriteEndStartElement(bool isEmpty) { }

	public void WriteEscapedText(byte[] chars, int offset, int count) { }

	public void WriteEscapedText(string value) { }

	public void WriteEscapedText(char[] chars, int offset, int count) { }

	public void WriteStartAttribute(string prefix, string localName) { }

	public void WriteStartElement(string prefix, string localName) { }

	public void WriteText(int ch) { }

	public void WriteText(char[] chars, int offset, int count) { }

	public void WriteText(string value) { }

	public void WriteText(byte[] chars, int offset, int count) { }

	public void WriteXmlnsAttribute(string prefix, string ns) { }

	private void WriteXmlnsAttribute(ref XmlnsAttribute xmlnsAttribute) { }

}

