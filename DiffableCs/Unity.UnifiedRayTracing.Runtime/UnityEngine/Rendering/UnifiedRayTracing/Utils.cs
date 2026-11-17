namespace UnityEngine.Rendering.UnifiedRayTracing;

internal static class Utils
{

	[Conditional("UNITY_ASSERTIONS")]
	public static void CheckArg(bool condition, string message) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void CheckArgIsNotNull(object obj, string argName) { }

	[Conditional("UNITY_ASSERTIONS")]
	public static void CheckArgRange(T value, T minIncluded, T maxExcluded, string argName) { }

	public static void Destroy(Object obj) { }

}

