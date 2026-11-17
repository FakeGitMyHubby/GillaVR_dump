namespace PlayFab.GroupsModels;

public class EntityWithLineage : PlayFabBaseModel
{
	public EntityKey Key; //Field offset: 0x10
	public Dictionary<string, EntityKey> Lineage; //Field offset: 0x18

	public EntityWithLineage() { }

}

