namespace Oculus.Platform;

public class BoolFromObjectConverter
{
	private const string DidUpdateField = null; //Field offset: 0x0
	private const string UpdatedChallengeIdsField = null; //Field offset: 0x0

	[Preserve]
	public BoolFromObjectConverter() { }

	private static bool IsLeaderboardUpdateStatusResponse(JObject jsonObject) { }

	public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer) { }

	public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer) { }

}

