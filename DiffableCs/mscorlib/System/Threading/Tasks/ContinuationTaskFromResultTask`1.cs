namespace System.Threading.Tasks;

internal sealed class ContinuationTaskFromResultTask`1 : Task
{
	private Task<TAntecedentResult> m_antecedent; //Field offset: 0x0

	public ContinuationTaskFromResultTask`1(Task<TAntecedentResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	internal override void InnerInvoke() { }

}

