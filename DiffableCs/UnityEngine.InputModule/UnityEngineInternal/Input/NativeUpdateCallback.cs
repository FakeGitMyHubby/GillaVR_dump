namespace UnityEngineInternal.Input;

internal delegate NativeUpdateCallback
{

	public NativeUpdateCallback(object object, nint method) { }

	public virtual void Invoke(NativeInputUpdateType updateType, NativeInputEventBuffer* buffer) { }

}

