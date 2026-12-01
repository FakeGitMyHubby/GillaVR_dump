namespace System.Data;

public class DataRowChangeEventArgs : EventArgs
{
	private readonly DataRow <Row>k__BackingField; //Field offset: 0x10
	private readonly DataRowAction <Action>k__BackingField; //Field offset: 0x18

	public DataRowChangeEventArgs(DataRow row, DataRowAction action) { }

}

