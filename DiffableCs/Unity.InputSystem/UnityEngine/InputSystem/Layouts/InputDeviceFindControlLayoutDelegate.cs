namespace UnityEngine.InputSystem.Layouts;

public delegate InputDeviceFindControlLayoutDelegate
{

	public InputDeviceFindControlLayoutDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ref InputDeviceDescription description, string matchedLayout, InputDeviceExecuteCommandDelegate executeDeviceCommand, AsyncCallback callback, object object) { }

	public virtual string EndInvoke(ref InputDeviceDescription description, IAsyncResult result) { }

	public virtual string Invoke(ref InputDeviceDescription description, string matchedLayout, InputDeviceExecuteCommandDelegate executeDeviceCommand) { }

}

