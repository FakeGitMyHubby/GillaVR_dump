namespace UnityEngine.Events;

internal class InvokableCall`1 : BaseInvokableCall
{
	private UnityAction<T> Delegate; //Field offset: 0x0

	protected event UnityAction<T> Delegate
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public InvokableCall`1(object target, MethodInfo theFunction) { }

	public InvokableCall`1(UnityAction<T> action) { }

	protected void add_Delegate(UnityAction<T> value) { }

	public override bool Find(object targetObj, MethodInfo method) { }

	public override void Invoke(object[] args) { }

	public virtual void Invoke(T args0) { }

	protected void remove_Delegate(UnityAction<T> value) { }

}

