namespace Oculus.Platform.Models;

[Preserve]
public class LinkedAccount
{
	[CompilerGenerated]
	private string <AccessToken>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ServiceProvider <ServiceProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x20

	[JsonProperty("access_token")]
	[Preserve]
	public string AccessToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ServiceProvider>))]
	[JsonProperty("service_provider")]
	[Preserve]
	public ServiceProvider ServiceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("user_id")]
	[Preserve]
	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LinkedAccount() { }

	[CompilerGenerated]
	public string get_AccessToken() { }

	[CompilerGenerated]
	public ServiceProvider get_ServiceProvider() { }

	[CompilerGenerated]
	public string get_UserId() { }

	[CompilerGenerated]
	public void set_AccessToken(string value) { }

	[CompilerGenerated]
	public void set_ServiceProvider(ServiceProvider value) { }

	[CompilerGenerated]
	public void set_UserId(string value) { }

	public string ToJson() { }

}

