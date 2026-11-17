namespace PlayFab.EconomyModels;

public class Content : PlayFabBaseModel
{
	public string Id; //Field offset: 0x10
	public string MaxClientVersion; //Field offset: 0x18
	public string MinClientVersion; //Field offset: 0x20
	public List<string> Tags; //Field offset: 0x28
	public string Type; //Field offset: 0x30
	public string Url; //Field offset: 0x38

	public Content() { }

}

