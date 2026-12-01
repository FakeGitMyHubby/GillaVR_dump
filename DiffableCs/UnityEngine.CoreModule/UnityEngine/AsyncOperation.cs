namespace UnityEngine;

public class AsyncOperation : YieldInstruction
{
	internal static class BindingsMarshaller
	{

		public static ResourceRequest ConvertToManaged(nint ptr) { }

	}

	internal nint m_Ptr; //Field offset: 0x10
	private Action<AsyncOperation> m_completeCallback; //Field offset: 0x18

	public event Action<AsyncOperation> completed
	{
		 add { } //Length: 220
		 remove { } //Length: 168
	}

	public bool allowSceneActivation
	{
		 set { } //Length: 84
	}

	public bool isDone
	{
		 get { } //Length: 76
	}

	public float progress
	{
		 get { } //Length: 76
	}

	public AsyncOperation() { }

	protected AsyncOperation(nint ptr) { }

	public void add_completed(Action<AsyncOperation> value) { }

	protected override void Finalize() { }

	public bool get_isDone() { }

	private static bool get_isDone_Injected(nint _unity_self) { }

	public float get_progress() { }

	private static float get_progress_Injected(nint _unity_self) { }

	private static void InternalDestroy(nint ptr) { }

	private static void InternalSetManagedObject(nint ptr, AsyncOperation self) { }

	internal void InvokeCompletionEvent() { }

	public void remove_completed(Action<AsyncOperation> value) { }

	public void set_allowSceneActivation(bool value) { }

	private static void set_allowSceneActivation_Injected(nint _unity_self, bool value) { }

}

