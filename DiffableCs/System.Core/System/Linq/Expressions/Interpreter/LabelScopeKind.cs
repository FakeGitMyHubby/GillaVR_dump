namespace System.Linq.Expressions.Interpreter;

internal enum LabelScopeKind : int
{
	Statement = null,
	Block = null,
	Switch = null,
	Lambda = null,
	Try = null,
	Catch = null,
	Finally = null,
	Filter = null,
	Expression = null,
}

