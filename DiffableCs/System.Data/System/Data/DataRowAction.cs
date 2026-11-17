namespace System.Data;

[Flags]
public enum DataRowAction : int
{
	Nothing = null,
	Delete = null,
	Change = null,
	Rollback = null,
	Commit = null,
	Add = null,
	ChangeOriginal = null,
	ChangeCurrentAndOriginal = null,
}

