namespace UnityEngine;

[NativeHeader("Modules/Subsystems/Subsystem.h")]
[UsedByNativeCode]
public class IntegratedSubsystem : IEquatable<HierarchyFlattenedNode>
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal nint m_Ptr; //Field offset: 0x10
	internal ISubsystemDescriptor m_SubsystemDescriptor; //Field offset: 0x18

	public bool running
	{
		 get { } //Length: 20
	}

	internal bool valid
	{
		 get { } //Length: 16
	}

	public IntegratedSubsystem() { }

	public void Destroy() { }

	public bool get_running() { }

	internal bool get_valid() { }

	internal bool IsRunning() { }

	private static bool IsRunning_Injected(nint _unity_self) { }

	internal void SetHandle(IntegratedSubsystem subsystem) { }

	private static void SetHandle_Injected(nint _unity_self, IntegratedSubsystem subsystem) { }

	public void Start() { }

	private static void Start_Injected(nint _unity_self) { }

	public void Stop() { }

	private static void Stop_Injected(nint _unity_self) { }

}

