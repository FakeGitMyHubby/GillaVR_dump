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

	private static AssemblyLoadedScopeIl2Cpp _currentAssemblyLoadedScope; //Field offset: 0x0
	private static DependencyOrderedNativeCallbackProvider _nativeCallbackProvider; //Field offset: 0x8

	private static void Internal_EnterAssembliesLoadedLifecycleScopes_PreDeserialization() { }

	private static void Internal_OnceCodeReloadSerializationDone() { }

}

