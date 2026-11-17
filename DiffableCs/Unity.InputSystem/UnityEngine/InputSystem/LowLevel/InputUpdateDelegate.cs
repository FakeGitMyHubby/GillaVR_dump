namespace UnityEngine.InputSystem.LowLevel;

internal delegate InputUpdateDelegate
{

	public InputUpdateDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(InputUpdateType updateType, ref InputEventBuffer eventBuffer, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(ref InputEventBuffer eventBuffer, IAsyncResult result) { }

	public virtual void Invoke(InputUpdateType updateType, ref InputEventBuffer eventBuffer) { }

}

