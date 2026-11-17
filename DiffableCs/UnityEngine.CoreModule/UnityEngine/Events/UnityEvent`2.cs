namespace UnityEngine.Events;

public class UnityEvent`2 : UnityEventBase
{
	private object[] m_InvokeArray; //Field offset: 0x0

	[RequiredByNativeCode]
	public UnityEvent`2() { }

	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	public void Invoke(T0 arg0, T1 arg1) { }

}

