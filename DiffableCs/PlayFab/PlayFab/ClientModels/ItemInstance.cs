namespace PlayFab.ClientModels;

public class ItemInstance : PlayFabBaseModel
{
	public string Annotation; //Field offset: 0x10
	public List<string> BundleContents; //Field offset: 0x18
	public string BundleParent; //Field offset: 0x20
	public string CatalogVersion; //Field offset: 0x28
	public Dictionary<string, string> CustomData; //Field offset: 0x30
	public string DisplayName; //Field offset: 0x38
	public Nullable<DateTime> Expiration; //Field offset: 0x40
	public string ItemClass; //Field offset: 0x50
	public string ItemId; //Field offset: 0x58
	public string ItemInstanceId; //Field offset: 0x60
	public Nullable<DateTime> PurchaseDate; //Field offset: 0x68
	public Nullable<int> RemainingUses; //Field offset: 0x78
	public string UnitCurrency; //Field offset: 0x80
	public uint UnitPrice; //Field offset: 0x88
	public Nullable<int> UsesIncrementedBy; //Field offset: 0x8C

	public ItemInstance() { }

}

