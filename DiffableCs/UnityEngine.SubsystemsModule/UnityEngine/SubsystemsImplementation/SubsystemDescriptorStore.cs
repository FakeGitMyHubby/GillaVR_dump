namespace UnityEngine.SubsystemsImplementation;

public static class SubsystemDescriptorStore
{
	private static List<IntegratedSubsystemDescriptor> s_IntegratedDescriptors; //Field offset: 0x0
	private static List<SubsystemDescriptorWithProvider> s_StandaloneDescriptors; //Field offset: 0x8
	private static List<SubsystemDescriptor> s_DeprecatedDescriptors; //Field offset: 0x10

	private static SubsystemDescriptorStore() { }

	private static void AddDescriptorSubset(List<TQueryType> copyFrom, List<T> copyTo) { }

	internal static void ClearManagedDescriptors() { }

	internal static void GetSubsystemDescriptors(List<TBaseTypeInList> descriptors) { }

	internal static void InitializeManagedDescriptor(nint ptr, IntegratedSubsystemDescriptor desc) { }

	internal static void RegisterDeprecatedDescriptor(SubsystemDescriptor descriptor) { }

	internal static void RegisterDescriptor(TBaseTypeInList descriptor, List<TQueryType> storeInList) { }

	private static void ReportSingleSubsystemAnalytics(string id) { }

	private static void ReportSingleSubsystemAnalytics_Injected(ref ManagedSpanWrapper id) { }

}

