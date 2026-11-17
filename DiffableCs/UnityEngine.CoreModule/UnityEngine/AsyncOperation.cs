namespace UnityEngine;

[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
[NativeHeader("Runtime/Misc/AsyncOperation.h")]
[RequiredByNativeCode]
public class AsyncOperation : YieldInstruction
{
	internal static class BindingsMarshaller
	{

		public static ResourceRequest ConvertToManaged(nint ptr) { }

	}

	[VisibleToOtherModules]
	internal nint m_Ptr; //Field offset: 0x10
	private Action<AsyncOperation> m_completeCallback; //Field offset: 0x18

	public event Action<AsyncOperation> completed
	{
		 add { } //Length: 220
		 remove { } //Length: 168
	}

	public bool allowSceneActivation
	{
		[NativeMethod("SetAllowSceneActivation")]
		 set { } //Length: 84
	}

	public bool isDone
	{
		[NativeMethod("IsDone")]
		 get { } //Length: 76
	}

	public float progress
	{
		[NativeMethod("GetProgress")]
		 get { } //Length: 76
	}

	public AsyncOperation() { }

	protected AsyncOperation(nint ptr) { }

	public void add_completed(Action<AsyncOperation> value) { }

	protected override void Finalize() { }

	[NativeMethod("IsDone")]
	public bool get_isDone() { }

	private static bool get_isDone_Injected(nint _unity_self) { }

	[NativeMethod("GetProgress")]
	public float get_progress() { }

	private static float get_progress_Injected(nint _unity_self) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", 2)]
	private static void InternalDestroy(nint ptr) { }

	[NativeMethod(IsThreadSafe = True)]
	[StaticAccessor("AsyncOperationBindings", 2)]
	private static void InternalSetManagedObject(nint ptr, AsyncOperation self) { }

	[RequiredByNativeCode]
	internal void InvokeCompletionEvent() { }

	public void remove_completed(Action<AsyncOperation> value) { }

	[NativeMethod("SetAllowSceneActivation")]
	public void set_allowSceneActivation(bool value) { }

	private static void set_allowSceneActivation_Injected(nint _unity_self, bool value) { }

}

