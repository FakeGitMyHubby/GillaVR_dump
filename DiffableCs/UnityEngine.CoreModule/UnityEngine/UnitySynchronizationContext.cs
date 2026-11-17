namespace UnityEngine;

internal sealed class UnitySynchronizationContext : SynchronizationContext
{
	[VisibleToOtherModules]
	internal static class MarshalledUnityObject
	{

		public static nint Marshal(T obj) { }

		public static nint MarshalNotNull(T obj) { }

		public static void TryThrowEditorNullExceptionObject(Object unityObj, string paramterName) { }

	}

	private readonly List<WorkRequest> m_AsyncWorkQueue; //Field offset: 0x18
	private readonly List<WorkRequest> m_CurrentFrameWork; //Field offset: 0x20
	private readonly int m_MainThreadID; //Field offset: 0x28
	private int m_TrackedCount; //Field offset: 0x2C

	internal int MainThreadId
	{
		 get { } //Length: 8
	}

	private UnitySynchronizationContext(int mainThreadID) { }

	private UnitySynchronizationContext(List<WorkRequest> queue, int mainThreadID) { }

	public override SynchronizationContext CreateCopy() { }

	public void Exec() { }

	[RequiredByNativeCode]
	private static bool ExecutePendingTasks(long millisecondsTimeout) { }

	[RequiredByNativeCode]
	private static void ExecuteTasks() { }

	internal int get_MainThreadId() { }

	private bool HasPendingTasks() { }

	[RequiredByNativeCode]
	private static void InitializeSynchronizationContext() { }

	public override void OperationCompleted() { }

	public override void OperationStarted() { }

	public override void Post(SendOrPostCallback callback, object state) { }

	public override void Send(SendOrPostCallback callback, object state) { }

}

