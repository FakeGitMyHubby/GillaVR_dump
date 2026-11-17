namespace UnityEngine;

internal class DomainReloadLifecycleController
{
	private struct HitInfo
	{
		public GameObject target; //Field offset: 0x0
		public Camera camera; //Field offset: 0x8

		public static bool Compare(HitInfo lhs, HitInfo rhs) { }

		public static bool op_Implicit(HitInfo exists) { }

		public void SendMessage(string name) { }

	}

	[NoAutoStaticsCleanup]
	private static AssemblyLoadedScopeIl2Cpp _currentAssemblyLoadedScope; //Field offset: 0x0
	[NoAutoStaticsCleanup]
	private static DependencyOrderedNativeCallbackProvider _nativeCallbackProvider; //Field offset: 0x8

	[RequiredByNativeCode]
	private static void Internal_EnterAssembliesLoadedLifecycleScopes_PreDeserialization() { }

	[RequiredByNativeCode]
	private static void Internal_OnceCodeReloadSerializationDone() { }

}

