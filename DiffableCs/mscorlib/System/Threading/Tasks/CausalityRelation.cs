namespace System.Threading.Tasks;

internal enum CausalityRelation : int
{
	AssignDelegate = null,
	Join = null,
	Choice = null,
	Cancel = null,
	Error = null,
}

