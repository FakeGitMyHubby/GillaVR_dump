namespace System.Data;

public delegate DataRowChangeEventHandler
{

	public DataRowChangeEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataRowChangeEventArgs e) { }

}

