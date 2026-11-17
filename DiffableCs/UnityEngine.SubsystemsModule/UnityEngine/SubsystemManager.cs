namespace UnityEngine;

[NativeHeader("Modules/Subsystems/SubsystemManager.h")]
public static class SubsystemManager
{
	[CompilerGenerated]
	private static Action beforeReloadSubsystems; //Field offset: 0x0
	[CompilerGenerated]
	private static Action afterReloadSubsystems; //Field offset: 0x8
	private static List<IntegratedSubsystem> s_IntegratedSubsystems; //Field offset: 0x10
	private static List<SubsystemWithProvider> s_StandaloneSubsystems; //Field offset: 0x18
	private static List<Subsystem> s_DeprecatedSubsystems; //Field offset: 0x20
	[CompilerGenerated]
	private static Action reloadSubsytemsStarted; //Field offset: 0x28
	[CompilerGenerated]
	private static Action reloadSubsytemsCompleted; //Field offset: 0x30

	private static SubsystemManager() { }

	private static void AddSubsystemSubset(List<TBaseTypeInList> copyFrom, List<TQueryType> copyTo) { }

	[RequiredByNativeCode]
	private static void ClearSubsystems() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal static IntegratedSubsystem GetIntegratedSubsystemByPtr(nint ptr) { }

	public static void GetSubsystemDescriptors(List<T> descriptors) { }

	public static void GetSubsystems(List<T> subsystems) { }

	[RequiredByNativeCode]
	private static void InitializeIntegratedSubsystem(nint ptr, IntegratedSubsystem subsystem) { }

	[RequiredByNativeCode]
	private static void ReloadSubsystemsCompleted() { }

	[RequiredByNativeCode]
	private static void ReloadSubsystemsStarted() { }

	internal static bool RemoveDeprecatedSubsystem(Subsystem subsystem) { }

	internal static void RemoveIntegratedSubsystemByPtr(nint ptr) { }

	internal static bool RemoveStandaloneSubsystem(SubsystemWithProvider subsystem) { }

	private static void StaticConstructScriptingClassMap() { }

}

