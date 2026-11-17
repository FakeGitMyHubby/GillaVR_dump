namespace PlayFab.EconomyModels;

public class CatalogItem : PlayFabBaseModel
{
	public List<CatalogAlternateId> AlternateIds; //Field offset: 0x10
	public List<Content> Contents; //Field offset: 0x18
	public string ContentType; //Field offset: 0x20
	public Nullable<DateTime> CreationDate; //Field offset: 0x28
	public EntityKey CreatorEntity; //Field offset: 0x38
	public List<DeepLink> DeepLinks; //Field offset: 0x40
	public string DefaultStackId; //Field offset: 0x48
	public Dictionary<string, string> Description; //Field offset: 0x50
	public object DisplayProperties; //Field offset: 0x58
	public string DisplayVersion; //Field offset: 0x60
	public Nullable<DateTime> EndDate; //Field offset: 0x68
	public string ETag; //Field offset: 0x78
	public string Id; //Field offset: 0x80
	public List<Image> Images; //Field offset: 0x88
	public Nullable<bool> IsHidden; //Field offset: 0x90
	public List<CatalogItemReference> ItemReferences; //Field offset: 0x98
	public Dictionary<string, KeywordSet> Keywords; //Field offset: 0xA0
	public Nullable<DateTime> LastModifiedDate; //Field offset: 0xA8
	public ModerationState Moderation; //Field offset: 0xB8
	public List<string> Platforms; //Field offset: 0xC0
	public CatalogPriceOptions PriceOptions; //Field offset: 0xC8
	public Rating Rating; //Field offset: 0xD0
	public RealMoneyPriceDetails RealMoneyPriceDetails; //Field offset: 0xD8
	public Nullable<DateTime> StartDate; //Field offset: 0xE0
	public StoreDetails StoreDetails; //Field offset: 0xF0
	public List<string> Tags; //Field offset: 0xF8
	public Dictionary<string, string> Title; //Field offset: 0x100
	public string Type; //Field offset: 0x108

	public CatalogItem() { }

}

