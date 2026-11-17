namespace PlayFab.Json;

[AttributeUsage(384)]
public class JsonProperty : Attribute
{
	public string PropertyName; //Field offset: 0x10
	public NullValueHandling NullValueHandling; //Field offset: 0x18

	public JsonProperty() { }

}

