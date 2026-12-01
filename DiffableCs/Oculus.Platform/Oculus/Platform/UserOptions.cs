namespace Oculus.Platform;

public class UserOptions
{
	public uint MaxUsers; //Field offset: 0x10
	public ServiceProvider[] ServiceProviders; //Field offset: 0x18
	public TimeWindow TimeWindow; //Field offset: 0x20

	public UserOptions() { }

	public void AddServiceProvider(ServiceProvider value) { }

	public void ClearServiceProviders() { }

	protected override void Finalize() { }

	public void SetMaxUsers(uint value) { }

	public void SetServiceProviders(ServiceProvider[] value) { }

	public void SetTimeWindow(TimeWindow value) { }

	public string ToJson() { }

}

