namespace System.Data;

internal delegate DataSetClearEventhandler
{

	public DataSetClearEventhandler(object object, nint method) { }

	public virtual void Invoke(object sender, DataTable table) { }

}

