namespace System.Data;

internal class ForeignKeyConstraintEnumerator : ConstraintEnumerator
{

	public ForeignKeyConstraintEnumerator(DataSet dataSet) { }

	public ForeignKeyConstraint GetForeignKeyConstraint() { }

	protected override bool IsValidCandidate(Constraint constraint) { }

}

