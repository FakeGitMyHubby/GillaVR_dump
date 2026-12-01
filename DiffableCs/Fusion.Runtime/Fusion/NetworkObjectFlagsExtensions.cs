namespace Fusion;

public static class NetworkObjectFlagsExtensions
{
	public const NetworkObjectFlags CurrentVersion = null; //Field offset: 0x0

	public static NetworkObjectInterestModes GetInterestMode(NetworkObjectFlags flags) { }

	public static NetworkObjectFlags GetVersion(NetworkObjectFlags flags) { }

	public static bool IsIgnored(NetworkObjectFlags flags) { }

	public static bool IsVersionCurrent(NetworkObjectFlags flags) { }

	public static NetworkObjectFlags SetCurrentVersion(NetworkObjectFlags flags) { }

	public static NetworkObjectFlags SetIgnored(NetworkObjectFlags flags, bool value) { }

	public static NetworkObjectFlags SetInterestMode(NetworkObjectFlags flags, NetworkObjectInterestModes value) { }

	private static NetworkObjectFlags SetWithMask(NetworkObjectFlags flags, NetworkObjectFlags value, NetworkObjectFlags mask) { }

}

