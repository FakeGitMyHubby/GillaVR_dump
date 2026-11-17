namespace System.Data;

public delegate DataColumnChangeEventHandler
{

	public DataColumnChangeEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataColumnChangeEventArgs e) { }

}

