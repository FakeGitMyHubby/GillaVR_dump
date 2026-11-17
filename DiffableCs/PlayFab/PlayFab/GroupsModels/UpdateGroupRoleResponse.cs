namespace PlayFab.GroupsModels;

public class UpdateGroupRoleResponse : PlayFabResultCommon
{
	public string OperationReason; //Field offset: 0x20
	public int ProfileVersion; //Field offset: 0x28
	public Nullable<OperationTypes> SetResult; //Field offset: 0x2C

	public UpdateGroupRoleResponse() { }

}

