namespace UnityEngine.Rendering;

public delegate ScaleFunc
{

	public ScaleFunc(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(Vector2Int size, AsyncCallback callback, object object) { }

	public virtual Vector2Int EndInvoke(IAsyncResult result) { }

	public virtual Vector2Int Invoke(Vector2Int size) { }

}

