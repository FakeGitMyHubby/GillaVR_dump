namespace Internal.Cryptography;

internal static class OidLookup
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static CreateValueCallback<HttpWebRequest, NtlmSession> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal NtlmSession <Authenticate>b__1_0(HttpWebRequest x) { }

	}

	private static readonly ConcurrentDictionary<string, string> s_lateBoundOidToFriendlyName; //Field offset: 0x0
	private static readonly ConcurrentDictionary<string, string> s_lateBoundFriendlyNameToOid; //Field offset: 0x8
	private static readonly Dictionary<string, string> s_friendlyNameToOid; //Field offset: 0x10
	private static readonly Dictionary<string, string> s_oidToFriendlyName; //Field offset: 0x18
	private static readonly Dictionary<string, string> s_compatOids; //Field offset: 0x20

	private static OidLookup() { }

	private static string NativeFriendlyNameToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

	private static string NativeOidToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups) { }

	private static bool ShouldUseCache(OidGroup oidGroup) { }

	public static string ToFriendlyName(string oid, OidGroup oidGroup, bool fallBackToAllGroups) { }

	public static string ToOid(string friendlyName, OidGroup oidGroup, bool fallBackToAllGroups) { }

}

