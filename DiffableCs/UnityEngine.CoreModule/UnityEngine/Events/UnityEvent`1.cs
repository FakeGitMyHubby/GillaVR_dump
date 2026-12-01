namespace UnityEngine.Events;

public class UnityEvent`1 : UnityEventBase
{
	private object[] m_InvokeArray; //Field offset: 0x0

	public UnityEvent`1() { }

	public void AddListener(UnityAction<T> call) { }

	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }

	private static BaseInvokableCall GetDelegate(UnityAction<T> action) { }

	public void Invoke(T arg0) { }

	public void RemoveListener(UnityAction<T> call) { }

}

