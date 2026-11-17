namespace Oculus.Platform;

[Preserve]
public class UserOptions
{
	[JsonProperty("max_users")]
	[Preserve]
	public uint MaxUsers; //Field offset: 0x10
	[JsonConverter(typeof(EnumArrayDescriptionConverter`1<Oculus.Platform.ServiceProvider>))]
	[JsonProperty("service_providers")]
	[Preserve]
	public ServiceProvider[] ServiceProviders; //Field offset: 0x18
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.TimeWindow>))]
	[JsonProperty("time_window")]
	[Preserve]
	public TimeWindow TimeWindow; //Field offset: 0x20

	[Preserve]
	public UserOptions() { }

	[Preserve]
	public void AddServiceProvider(ServiceProvider value) { }

	[Preserve]
	public void ClearServiceProviders() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetMaxUsers(uint value) { }

	[Preserve]
	public void SetServiceProviders(ServiceProvider[] value) { }

	[Preserve]
	public void SetTimeWindow(TimeWindow value) { }

	public string ToJson() { }

}

