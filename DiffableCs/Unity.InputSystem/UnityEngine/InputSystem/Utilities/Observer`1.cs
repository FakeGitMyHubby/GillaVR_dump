namespace UnityEngine.InputSystem.Utilities;

internal class Observer`1 : Action<MessageType>
{
	private Action<TValue> m_OnNext; //Field offset: 0x0
	private Action m_OnCompleted; //Field offset: 0x0

	public Observer`1(Action<TValue> onNext, Action onCompleted = null) { }

	public void OnCompleted() { }

	public void OnError(Exception error) { }

	public void OnNext(TValue evt) { }

}

