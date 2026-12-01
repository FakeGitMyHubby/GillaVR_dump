namespace System.Threading.Tasks;

internal sealed class ContinuationResultTaskFromResultTask`2
{
	private Task<TResult> m_antecedent; //Field offset: 0x0

	public ContinuationResultTaskFromResultTask`2(Task<TResult> antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions) { }

	internal override void InnerInvoke() { }

}

