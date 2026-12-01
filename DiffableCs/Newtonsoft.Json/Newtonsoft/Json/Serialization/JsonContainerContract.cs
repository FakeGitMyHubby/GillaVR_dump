namespace Newtonsoft.Json.Serialization;

public class JsonContainerContract : JsonContract
{
	private JsonContract _itemContract; //Field offset: 0x90
	private JsonContract _finalItemContract; //Field offset: 0x98
	private JsonConverter <ItemConverter>k__BackingField; //Field offset: 0xA0
	private Nullable<bool> <ItemIsReference>k__BackingField; //Field offset: 0xA8
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; //Field offset: 0xAC
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; //Field offset: 0xB4

	internal JsonContract FinalItemContract
	{
		 get { } //Length: 8
	}

	internal JsonContract ItemContract
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	public JsonConverter ItemConverter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<bool> ItemIsReference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<TypeNameHandling> ItemTypeNameHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal JsonContainerContract(Type underlyingType) { }

	internal JsonContract get_FinalItemContract() { }

	internal JsonContract get_ItemContract() { }

	public JsonConverter get_ItemConverter() { }

	public Nullable<bool> get_ItemIsReference() { }

	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	internal void set_ItemContract(JsonContract value) { }

	public void set_ItemConverter(JsonConverter value) { }

	public void set_ItemIsReference(Nullable<bool> value) { }

	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

}

