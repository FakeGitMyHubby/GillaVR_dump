namespace Fusion.Protocol;

[Extension]
internal static class GenerateFlagsExtensionsExtensions_internal
{

	[Extension]
	public static bool Has(JoinRequests flag, JoinRequests value) { }

	[Extension]
	public static bool Has(JoinRequests flag, JoinRequests value, JoinRequests mask) { }

	[Extension]
	public static bool Has(StartRequests flag, StartRequests value) { }

	[Extension]
	public static bool Has(StartRequests flag, StartRequests value, StartRequests mask) { }

	[Extension]
	public static bool HasAny(JoinRequests flag, JoinRequests value) { }

	[Extension]
	public static bool HasAny(StartRequests flag, StartRequests value) { }

	[Extension]
	public static bool HasNone(JoinRequests flag, JoinRequests value) { }

	[Extension]
	public static bool HasNone(StartRequests flag, StartRequests value) { }

	[Extension]
	public static bool HasNot(JoinRequests flag, JoinRequests value) { }

	[Extension]
	public static bool HasNot(JoinRequests flag, JoinRequests value, JoinRequests mask) { }

	[Extension]
	public static bool HasNot(StartRequests flag, StartRequests value) { }

	[Extension]
	public static bool HasNot(StartRequests flag, StartRequests value, StartRequests mask) { }

}

