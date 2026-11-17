namespace System.Data;

public delegate DataTableNewRowEventHandler
{

	public DataTableNewRowEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataTableNewRowEventArgs e) { }

}

