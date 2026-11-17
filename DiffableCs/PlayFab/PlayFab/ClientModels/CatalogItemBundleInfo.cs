namespace PlayFab.ClientModels;

public class CatalogItemBundleInfo : PlayFabBaseModel
{
	public List<string> BundledItems; //Field offset: 0x10
	public List<string> BundledResultTables; //Field offset: 0x18
	public Dictionary<string, uint> BundledVirtualCurrencies; //Field offset: 0x20

	public CatalogItemBundleInfo() { }

}

