namespace Unity.Collections;

[NativeClass(null)]
internal struct NativeArrayDisposeJob : Action<NetworkRunner, HostMigrationToken>
{
	internal NativeArrayDispose Data; //Field offset: 0x0

	public void Execute() { }

	[RequiredByNativeCode]
	internal static void RegisterNativeArrayDisposeJobReflectionData() { }

}

