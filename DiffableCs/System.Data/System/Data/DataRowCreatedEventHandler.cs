namespace System.Data;

internal delegate DataRowCreatedEventHandler
{

	public DataRowCreatedEventHandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataRow r) { }

}

