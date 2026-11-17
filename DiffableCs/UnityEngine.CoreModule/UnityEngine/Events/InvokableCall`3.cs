namespace UnityEngine.Events;

internal class InvokableCall`3 : BaseInvokableCall
{
	[CompilerGenerated]
	private UnityAction<T1, T2, T3> Delegate; //Field offset: 0x0

	public InvokableCall`3(object target, MethodInfo theFunction) { }

	public override bool Find(object targetObj, MethodInfo method) { }

	public override void Invoke(object[] args) { }

	public void Invoke(T1 args0, T2 args1, T3 args2) { }

}

