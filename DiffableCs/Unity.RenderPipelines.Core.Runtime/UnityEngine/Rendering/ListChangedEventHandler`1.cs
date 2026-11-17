namespace UnityEngine.Rendering;

public delegate ListChangedEventHandler`1
{

	public ListChangedEventHandler`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ObservableList<T> sender, ListChangedEventArgs<T> e, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(ObservableList<T> sender, ListChangedEventArgs<T> e) { }

}

