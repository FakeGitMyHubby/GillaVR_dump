namespace PlayFab.CloudScriptModels;

public class LocationModel : PlayFabBaseModel
{
	public string City; //Field offset: 0x10
	public Nullable<ContinentCode> ContinentCode; //Field offset: 0x18
	public Nullable<CountryCode> CountryCode; //Field offset: 0x20
	public Nullable<double> Latitude; //Field offset: 0x28
	public Nullable<double> Longitude; //Field offset: 0x38

	public LocationModel() { }

}

