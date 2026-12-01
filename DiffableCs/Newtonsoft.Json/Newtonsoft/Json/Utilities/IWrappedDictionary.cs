namespace Newtonsoft.Json.Utilities;

internal interface IWrappedDictionary : KeyValuePair<XrStructureType, HashSet<XrPollEventCallback>>, T, KeyValuePair<__Canon, KeyValuePair<__Canon, __Canon>>
{

	public object UnderlyingDictionary
	{
		 get { } //Length: 0
	}

	public object get_UnderlyingDictionary() { }

}

