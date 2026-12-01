namespace Newtonsoft.Json.Converters;

internal interface IXmlElement : LckResult<LckCaptureType>
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public bool get_IsEmpty() { }

	public string GetPrefixOfNamespace(string namespaceUri) { }

	public void SetAttributeNode(IXmlNode attribute) { }

}

