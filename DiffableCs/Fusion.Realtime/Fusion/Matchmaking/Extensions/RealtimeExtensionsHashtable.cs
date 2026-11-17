namespace Fusion.Matchmaking.Extensions;

[Extension]
internal static class RealtimeExtensionsHashtable
{
	private static readonly StreamBuffer Buffer; //Field offset: 0x0
	private static readonly Protocol18 Protocol; //Field offset: 0x8

	private static RealtimeExtensionsHashtable() { }

	[Extension]
	public static int CalculateTotalSize(PhotonHashtable hashtable) { }

	[Extension]
	public static Dictionary<string, SessionProperty> ConvertToDictionaryProperty(PhotonHashtable customProperties) { }

	[Extension]
	public static PhotonHashtable ConvertToHashtable(Dictionary<string, SessionProperty> properties) { }

}

