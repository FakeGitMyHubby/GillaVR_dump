namespace Newtonsoft.Json;

public sealed class JsonArrayAttribute : JsonContainerAttribute
{
	private bool _allowNullItems; //Field offset: 0x68

	public bool AllowNullItems
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonArrayAttribute() { }

	public JsonArrayAttribute(bool allowNullItems) { }

	public JsonArrayAttribute(string id) { }

	public bool get_AllowNullItems() { }

	public void set_AllowNullItems(bool value) { }

}

