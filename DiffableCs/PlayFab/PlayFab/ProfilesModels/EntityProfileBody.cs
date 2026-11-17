namespace PlayFab.ProfilesModels;

public class EntityProfileBody : PlayFabBaseModel
{
	public string AvatarUrl; //Field offset: 0x10
	public DateTime Created; //Field offset: 0x18
	public string DisplayName; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string EntityChain; //Field offset: 0x30
	public List<string> ExperimentVariants; //Field offset: 0x38
	public Dictionary<string, EntityProfileFileMetadata> Files; //Field offset: 0x40
	public string Language; //Field offset: 0x48
	public EntityLineage Lineage; //Field offset: 0x50
	public Dictionary<string, EntityDataObject> Objects; //Field offset: 0x58
	public List<EntityPermissionStatement> Permissions; //Field offset: 0x60
	public Dictionary<string, EntityStatisticValue> Statistics; //Field offset: 0x68
	public Dictionary<string, StatisticColumnCollection> StatisticsColumnDetails; //Field offset: 0x70
	public int VersionNumber; //Field offset: 0x78

	public EntityProfileBody() { }

}

