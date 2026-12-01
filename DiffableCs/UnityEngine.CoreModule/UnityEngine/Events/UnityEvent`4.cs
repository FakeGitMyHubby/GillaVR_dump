namespace UnityEngine.Events;

public class UnityEvent`4 : UnityEventBase
{
	private object[] m_InvokeArray; //Field offset: 0x0

	public UnityEvent`4() { }

	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	public void Invoke(T2 arg0, T3 arg1, T0 arg2, T1 arg3) { }

}

