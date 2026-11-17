namespace PlayFab.DataModels;

public class SetObject : PlayFabBaseModel
{
	public object DataObject; //Field offset: 0x10
	public Nullable<bool> DeleteObject; //Field offset: 0x18
	public string EscapedDataObject; //Field offset: 0x20
	public string ObjectName; //Field offset: 0x28

	public SetObject() { }

}

