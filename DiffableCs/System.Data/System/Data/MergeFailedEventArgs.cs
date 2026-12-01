namespace System.Data;

public class MergeFailedEventArgs : EventArgs
{
	private readonly DataTable <Table>k__BackingField; //Field offset: 0x10
	private readonly string <Conflict>k__BackingField; //Field offset: 0x18

	public string Conflict
	{
		 get { } //Length: 8
	}

	public MergeFailedEventArgs(DataTable table, string conflict) { }

	public string get_Conflict() { }

}

