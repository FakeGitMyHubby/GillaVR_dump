namespace Oculus.Platform;

[Preserve]
public class AvatarEditorOptions
{
	[JsonProperty("source_override")]
	[Preserve]
	public string SourceOverride; //Field offset: 0x10

	[Preserve]
	public AvatarEditorOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetSourceOverride(string value) { }

	public string ToJson() { }

}

