namespace Oculus.Platform;

public class AnalyticsSettings
{
	public string Difficulty; //Field offset: 0x10
	public string GameMode; //Field offset: 0x18
	public string[] Cosmetics; //Field offset: 0x20

	public AnalyticsSettings() { }

	protected override void Finalize() { }

	public void SetCosmetics(string[] value) { }

	public void SetDifficulty(string value) { }

	public void SetGameMode(string value) { }

	public string ToJson() { }

}

