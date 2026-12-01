namespace Oculus.Platform.Models;

public class LinkedAccount
{
	private string <AccessToken>k__BackingField; //Field offset: 0x10
	private ServiceProvider <ServiceProvider>k__BackingField; //Field offset: 0x18
	private string <UserId>k__BackingField; //Field offset: 0x20

	public string AccessToken
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ServiceProvider ServiceProvider
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LinkedAccount() { }

	public string get_AccessToken() { }

	public ServiceProvider get_ServiceProvider() { }

	public string get_UserId() { }

	public void set_AccessToken(string value) { }

	public void set_ServiceProvider(ServiceProvider value) { }

	public void set_UserId(string value) { }

	public string ToJson() { }

}

