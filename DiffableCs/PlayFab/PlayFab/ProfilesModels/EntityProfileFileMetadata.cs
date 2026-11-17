namespace PlayFab.ProfilesModels;

public class EntityProfileFileMetadata : PlayFabBaseModel
{
	public string Checksum; //Field offset: 0x10
	public string FileName; //Field offset: 0x18
	public DateTime LastModified; //Field offset: 0x20
	public int Size; //Field offset: 0x28

	public EntityProfileFileMetadata() { }

}

