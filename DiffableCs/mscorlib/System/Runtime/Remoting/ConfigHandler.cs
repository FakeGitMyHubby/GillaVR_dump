namespace System.Runtime.Remoting;

internal class ConfigHandler : T
{
	private ArrayList typeEntries; //Field offset: 0x10
	private ArrayList channelInstances; //Field offset: 0x18
	private ChannelData currentChannel; //Field offset: 0x20
	private Stack currentProviderData; //Field offset: 0x28
	private string currentClientUrl; //Field offset: 0x30
	private string appName; //Field offset: 0x38
	private string currentXmlPath; //Field offset: 0x40
	private bool onlyDelayedChannels; //Field offset: 0x48

	public ConfigHandler(bool onlyDelayedChannels) { }

	private bool CheckPath(string path) { }

	private string ExtractAssembly(ref string type) { }

	private string GetNotNull(IAttrList attrs, string name) { }

	public void OnChars(string ch) { }

	public void OnEndElement(string name) { }

	public void OnEndParsing(SmallXmlParser parser) { }

	public void OnIgnorableWhitespace(string s) { }

	public void OnProcessingInstruction(string name, string text) { }

	public void OnStartElement(string name, IAttrList attrs) { }

	public void OnStartParsing(SmallXmlParser parser) { }

	public void ParseElement(string name, IAttrList attrs) { }

	private TimeSpan ParseTime(string s) { }

	private void ReadChannel(IAttrList attrs, bool isTemplate) { }

	private void ReadClientActivated(IAttrList attrs) { }

	private void ReadClientWellKnown(IAttrList attrs) { }

	private void ReadCustomProviderData(string name, IAttrList attrs) { }

	private void ReadInteropXml(IAttrList attrs, bool isElement) { }

	private void ReadLifetine(IAttrList attrs) { }

	private void ReadPreload(IAttrList attrs) { }

	private ProviderData ReadProvider(string name, IAttrList attrs, bool isTemplate) { }

	private void ReadServiceActivated(IAttrList attrs) { }

	private void ReadServiceWellKnown(IAttrList attrs) { }

	private void ValidatePath(string element, string[] paths) { }

}

