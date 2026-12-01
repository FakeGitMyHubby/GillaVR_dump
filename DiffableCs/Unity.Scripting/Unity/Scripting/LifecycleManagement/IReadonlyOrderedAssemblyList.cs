namespace Unity.Scripting.LifecycleManagement;

internal interface IReadonlyOrderedAssemblyList : T, PlayFabRequestEvent<LinkAndroidDeviceIDRequest>, T, PlayFabRequestEvent<LinkAndroidDeviceIDRequest>
{

	public bool Contains(string assemblyName) { }

	public bool Contains(AssemblyName assemblyName) { }

}

