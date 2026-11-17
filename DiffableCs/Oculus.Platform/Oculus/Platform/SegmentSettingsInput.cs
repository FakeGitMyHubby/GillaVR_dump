namespace Oculus.Platform;

[Preserve]
public class SegmentSettingsInput
{
	[JsonProperty("cosmetics")]
	[Preserve]
	public string[] Cosmetics; //Field offset: 0x10
	[JsonProperty("difficulty")]
	[Preserve]
	public string Difficulty; //Field offset: 0x18
	[JsonProperty("game_mode")]
	[Preserve]
	public string GameMode; //Field offset: 0x20

	[Preserve]
	public SegmentSettingsInput() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetCosmetics(string[] value) { }

	[Preserve]
	public void SetDifficulty(string value) { }

	[Preserve]
	public void SetGameMode(string value) { }

	public string ToJson() { }

}

