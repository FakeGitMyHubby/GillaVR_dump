namespace System.Collections.Specialized;

public delegate NotifyCollectionChangedEventHandler
{

	public NotifyCollectionChangedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, NotifyCollectionChangedEventArgs e) { }

}

