namespace System.Data;

internal sealed class ChildForeignKeyConstraintEnumerator : ForeignKeyConstraintEnumerator
{
	private readonly DataTable _table; //Field offset: 0x28

	public ChildForeignKeyConstraintEnumerator(DataSet dataSet, DataTable inTable) { }

	protected override bool IsValidCandidate(Constraint constraint) { }

}

