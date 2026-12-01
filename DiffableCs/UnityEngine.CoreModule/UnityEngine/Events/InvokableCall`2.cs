namespace UnityEngine.Events;

internal class InvokableCall`2 : BaseInvokableCall
{
	private UnityAction<T, T1> Delegate; //Field offset: 0x0

	public InvokableCall`2(object target, MethodInfo theFunction) { }

	public override bool Find(object targetObj, MethodInfo method) { }

	public override void Invoke(object[] args) { }

	public void Invoke(T args0, T1 args1) { }

}

