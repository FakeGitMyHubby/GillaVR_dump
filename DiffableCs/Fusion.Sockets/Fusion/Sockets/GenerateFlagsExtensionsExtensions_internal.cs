namespace Fusion.Sockets;

[Extension]
internal static class GenerateFlagsExtensionsExtensions_internal
{

	[Extension]
	public static bool Has(NetSocketFlags flag, NetSocketFlags value) { }

	[Extension]
	public static bool Has(NetSocketFlags flag, NetSocketFlags value, NetSocketFlags mask) { }

	[Extension]
	public static bool HasAny(NetSocketFlags flag, NetSocketFlags value) { }

	[Extension]
	public static bool HasNone(NetSocketFlags flag, NetSocketFlags value) { }

	[Extension]
	public static bool HasNot(NetSocketFlags flag, NetSocketFlags value) { }

	[Extension]
	public static bool HasNot(NetSocketFlags flag, NetSocketFlags value, NetSocketFlags mask) { }

}

