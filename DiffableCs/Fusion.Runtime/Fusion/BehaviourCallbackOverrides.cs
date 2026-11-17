namespace Fusion;

internal static class BehaviourCallbackOverrides
{

	public static BehaviourCallbackFlags Compute(Type type) { }

	private static BehaviourCallbackFlags ComputePreRender(Type type) { }

	internal static MethodInfo GetOverrideMethod(Type type, Type declaringType, string methodName) { }

	public static bool HasOverride(Type type, string methodName, Type[] excludedDeclaringTypes) { }

}

