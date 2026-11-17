namespace Fusion.Matchmaking;

[Extension]
public static class RealtimeClientExtensions
{
	public const string FusionPluginName = null; //Field offset: 0x0
	private const string ServerHostCn = null; //Field offset: 0x0
	private const string RegionCnID = null; //Field offset: 0x0
	private static readonly SendOptions OptionsUnreliable; //Field offset: 0x0
	private static readonly SendOptions OptionsReliable; //Field offset: 0x8

	private static RealtimeClientExtensions() { }

	[Extension]
	internal static ValueTuple<EnterRoomArgs, JoinRandomRoomArgs> BuildRoomArgs(RealtimeClient client, TypedLobby typedLobby, string roomName, int maxPlayers, Dictionary<string, SessionProperty> customProperties, bool isOpen, bool isVisible, int emptyRoomTtl, bool extendedTtl, MatchmakingMode matchmakingMode) { }

	private static void BuildSessionCustomPropertyHolders(Dictionary<string, SessionProperty> customProperties, out PhotonHashtable sessionCustomProperties, out object[] publicSessionProperties) { }

	[Extension]
	internal static bool IsEncryptionEnabled(RealtimeClient client) { }

	private static Type LoadPhotonEncryptorType() { }

	[Extension]
	internal static bool SendEvent(RealtimeClient client, int target, byte eventCode, byte* buffer, int bufferLength, bool reliable) { }

	[Extension]
	internal static AppSettings SetupAppSettings(AppSettings appSettings) { }

	[Extension]
	public static RealtimeClient SetupForFusion(RealtimeClient client, FusionAppSettings appSettings = null) { }

	[Extension]
	internal static bool UpdateRoomIsOpen(RealtimeClient client, bool value) { }

	[Extension]
	internal static bool UpdateRoomIsVisible(RealtimeClient client, bool value) { }

	[Extension]
	internal static bool UpdateRoomProperties(RealtimeClient client, Dictionary<string, SessionProperty> customProperties) { }

}

