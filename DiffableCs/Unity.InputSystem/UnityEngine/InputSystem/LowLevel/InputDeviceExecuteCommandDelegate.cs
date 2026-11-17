namespace UnityEngine.InputSystem.LowLevel;

public delegate InputDeviceExecuteCommandDelegate
{

	public InputDeviceExecuteCommandDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ref InputDeviceCommand command, AsyncCallback callback, object object) { }

	public virtual long EndInvoke(ref InputDeviceCommand command, IAsyncResult result) { }

	public virtual long Invoke(ref InputDeviceCommand command) { }

}

