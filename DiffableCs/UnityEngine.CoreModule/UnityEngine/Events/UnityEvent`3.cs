namespace UnityEngine.Events;

public class UnityEvent`3 : UnityEventBase
{
	private object[] m_InvokeArray; //Field offset: 0x0

	public UnityEvent`3() { }

	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	public void Invoke(T1 arg0, T2 arg1, T0 arg2) { }

}

