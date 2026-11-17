namespace System.Data;

public delegate DataTableClearEventHandler
{

	public DataTableClearEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataTableClearEventArgs e) { }

}

