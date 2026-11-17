namespace PlayFab.ClientModels;

public class CatalogItemContainerInfo : PlayFabBaseModel
{
	public List<string> ItemContents; //Field offset: 0x10
	public string KeyItemId; //Field offset: 0x18
	public List<string> ResultTableContents; //Field offset: 0x20
	public Dictionary<string, uint> VirtualCurrencyContents; //Field offset: 0x28

	public CatalogItemContainerInfo() { }

}

