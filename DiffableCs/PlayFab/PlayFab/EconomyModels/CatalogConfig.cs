namespace PlayFab.EconomyModels;

public class CatalogConfig : PlayFabBaseModel
{
	public List<EntityKey> AdminEntities; //Field offset: 0x10
	public CatalogSpecificConfig Catalog; //Field offset: 0x18
	public List<DeepLinkFormat> DeepLinkFormats; //Field offset: 0x20
	public List<DisplayPropertyIndexInfo> DisplayPropertyIndexInfos; //Field offset: 0x28
	public FileConfig File; //Field offset: 0x30
	public ImageConfig Image; //Field offset: 0x38
	public bool IsCatalogEnabled; //Field offset: 0x40
	public List<string> Platforms; //Field offset: 0x48
	public ReviewConfig Review; //Field offset: 0x50
	public List<EntityKey> ReviewerEntities; //Field offset: 0x58
	public UserGeneratedContentSpecificConfig UserGeneratedContent; //Field offset: 0x60

	public CatalogConfig() { }

}

