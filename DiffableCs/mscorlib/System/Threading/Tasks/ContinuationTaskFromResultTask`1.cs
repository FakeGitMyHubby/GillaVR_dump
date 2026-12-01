namespace System.Threading.Tasks;

internal sealed class ContinuationTaskFromResultTask`1 : Task
{
	private Task<TResult> m_antecedent; //Field offset: 0x0

	public ContinuationTaskFromResultTask`1(Task<TResult> antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	internal override void InnerInvoke() { }

}

