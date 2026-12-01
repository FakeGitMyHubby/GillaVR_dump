namespace System.Data;

public class DataColumnChangeEventArgs : EventArgs
{
	private DataColumn _column; //Field offset: 0x10
	private readonly DataRow <Row>k__BackingField; //Field offset: 0x18
	private object <ProposedValue>k__BackingField; //Field offset: 0x20

	public object ProposedValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal DataColumnChangeEventArgs(DataRow row) { }

	public DataColumnChangeEventArgs(DataRow row, DataColumn column, object value) { }

	public object get_ProposedValue() { }

	internal void InitializeColumnChangeEvent(DataColumn column, object value) { }

	public void set_ProposedValue(object value) { }

}

