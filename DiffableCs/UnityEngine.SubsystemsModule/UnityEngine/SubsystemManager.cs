namespace UnityEngine;

public static class SubsystemManager
{
	private static Action beforeReloadSubsystems; //Field offset: 0x0
	private static Action afterReloadSubsystems; //Field offset: 0x8
	private static List<IntegratedSubsystem> s_IntegratedSubsystems; //Field offset: 0x10
	private static List<SubsystemWithProvider> s_StandaloneSubsystems; //Field offset: 0x18
	private static List<Subsystem> s_DeprecatedSubsystems; //Field offset: 0x20
	private static Action reloadSubsytemsStarted; //Field offset: 0x28
	private static Action reloadSubsytemsCompleted; //Field offset: 0x30

	private static SubsystemManager() { }

	private static void AddSubsystemSubset(List<T> copyFrom, List<T> copyTo) { }

	private static void ClearSubsystems() { }

	internal static IntegratedSubsystem GetIntegratedSubsystemByPtr(nint ptr) { }

	public static void GetSubsystemDescriptors(List<TSubsystemDescriptor> descriptors) { }

	public static void GetSubsystems(List<TSubsystem> subsystems) { }

	private static void InitializeIntegratedSubsystem(nint ptr, IntegratedSubsystem subsystem) { }

	private static void ReloadSubsystemsCompleted() { }

	private static void ReloadSubsystemsStarted() { }

	internal static bool RemoveDeprecatedSubsystem(Subsystem subsystem) { }

	internal static void RemoveIntegratedSubsystemByPtr(nint ptr) { }

	internal static bool RemoveStandaloneSubsystem(SubsystemWithProvider subsystem) { }

	private static void StaticConstructScriptingClassMap() { }

}

