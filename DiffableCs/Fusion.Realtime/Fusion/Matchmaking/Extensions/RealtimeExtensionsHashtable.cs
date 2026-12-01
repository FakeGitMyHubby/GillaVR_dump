namespace Fusion.Matchmaking.Extensions;

internal static class RealtimeExtensionsHashtable
{
	private static readonly StreamBuffer Buffer; //Field offset: 0x0
	private static readonly Protocol18 Protocol; //Field offset: 0x8

	private static RealtimeExtensionsHashtable() { }

	public static int CalculateTotalSize(PhotonHashtable hashtable) { }

	public static Dictionary<string, SessionProperty> ConvertToDictionaryProperty(PhotonHashtable customProperties) { }

	public static PhotonHashtable ConvertToHashtable(Dictionary<string, SessionProperty> properties) { }

}

