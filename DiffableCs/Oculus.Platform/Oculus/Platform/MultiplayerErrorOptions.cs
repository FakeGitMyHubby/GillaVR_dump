namespace Oculus.Platform;

[Preserve]
public class MultiplayerErrorOptions
{
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.MultiplayerErrorErrorKey>))]
	[JsonProperty("error_key")]
	[Preserve]
	public MultiplayerErrorErrorKey ErrorKey; //Field offset: 0x10

	[Preserve]
	public MultiplayerErrorOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetErrorKey(MultiplayerErrorErrorKey value) { }

	public string ToJson() { }

}

