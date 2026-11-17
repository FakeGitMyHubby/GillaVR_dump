namespace System.Data;

public delegate MergeFailedEventHandler
{

	public MergeFailedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, MergeFailedEventArgs e) { }

}

