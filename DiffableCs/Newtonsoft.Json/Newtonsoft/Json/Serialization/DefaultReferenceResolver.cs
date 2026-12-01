namespace Newtonsoft.Json.Serialization;

internal class DefaultReferenceResolver : KeyValuePair<__Canon, bool>
{
	private int _referenceCount; //Field offset: 0x10

	public DefaultReferenceResolver() { }

	public void AddReference(object context, string reference, object value) { }

	private BidirectionalDictionary<string, object> GetMappings(object context) { }

	public string GetReference(object context, object value) { }

	public bool IsReferenced(object context, object value) { }

	public object ResolveReference(object context, string reference) { }

}

