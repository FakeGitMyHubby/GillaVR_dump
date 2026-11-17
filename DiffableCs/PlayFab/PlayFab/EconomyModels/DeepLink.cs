namespace PlayFab.EconomyModels;

public class DeepLink : PlayFabBaseModel
{
	public string Platform; //Field offset: 0x10
	public string Url; //Field offset: 0x18

	public DeepLink() { }

}

