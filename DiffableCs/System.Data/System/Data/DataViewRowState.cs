namespace System.Data;

[Flags]
public enum DataViewRowState : int
{
	None = null,
	Unchanged = null,
	Added = null,
	Deleted = null,
	ModifiedCurrent = null,
	ModifiedOriginal = null,
	OriginalRows = null,
	CurrentRows = null,
}

