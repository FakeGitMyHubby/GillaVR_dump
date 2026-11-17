namespace UnityEngine.XR.OpenXR.NativeTypes;

public delegate XrPollEventCallback
{

	public XrPollEventCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(XrEventDataBaseHeader* eventData, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(XrEventDataBaseHeader* eventData) { }

}

