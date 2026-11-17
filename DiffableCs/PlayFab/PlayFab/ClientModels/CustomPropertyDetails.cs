namespace PlayFab.ClientModels;

public class CustomPropertyDetails : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public object Value; //Field offset: 0x18

	public CustomPropertyDetails() { }

}

