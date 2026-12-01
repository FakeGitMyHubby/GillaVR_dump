namespace Mono.Xml;

internal class SecurityParser : SmallXmlParser, Func<byte[], NetAddress, bool>
{
	private SecurityElement root; //Field offset: 0x68
	private SecurityElement current; //Field offset: 0x70
	private Stack stack; //Field offset: 0x78

	public SecurityParser() { }

	public void LoadXml(string xml) { }

	public void OnChars(string ch) { }

	public void OnEndElement(string name) { }

	public void OnEndParsing(SmallXmlParser parser) { }

	public void OnIgnorableWhitespace(string s) { }

	public void OnProcessingInstruction(string name, string text) { }

	public void OnStartElement(string name, IAttrList attrs) { }

	public void OnStartParsing(SmallXmlParser parser) { }

	public SecurityElement ToXml() { }

}

