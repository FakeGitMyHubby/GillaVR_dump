namespace UnityEngine.InputSystem.LowLevel;

public delegate InputDeviceCommandDelegate
{

	public InputDeviceCommandDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(InputDevice device, InputDeviceCommand* command, AsyncCallback callback, object object) { }

	public virtual Nullable<long> EndInvoke(IAsyncResult result) { }

	public virtual Nullable<long> Invoke(InputDevice device, InputDeviceCommand* command) { }

}

