namespace Fusion;

[Extension]
public static class NetworkObjectFlagsExtensions
{
	public const NetworkObjectFlags CurrentVersion = null; //Field offset: 0x0

	[Extension]
	public static NetworkObjectInterestModes GetInterestMode(NetworkObjectFlags flags) { }

	[Extension]
	public static NetworkObjectFlags GetVersion(NetworkObjectFlags flags) { }

	[Extension]
	public static bool IsIgnored(NetworkObjectFlags flags) { }

	[Extension]
	public static bool IsVersionCurrent(NetworkObjectFlags flags) { }

	[Extension]
	public static NetworkObjectFlags SetCurrentVersion(NetworkObjectFlags flags) { }

	[Extension]
	public static NetworkObjectFlags SetIgnored(NetworkObjectFlags flags, bool value) { }

	[Extension]
	public static NetworkObjectFlags SetInterestMode(NetworkObjectFlags flags, NetworkObjectInterestModes value) { }

	private static NetworkObjectFlags SetWithMask(NetworkObjectFlags flags, NetworkObjectFlags value, NetworkObjectFlags mask) { }

}

