namespace UnityEngine.EventSystems;

public interface ICancelHandler : NativeArray<T>
{

	public void OnCancel(BaseEventData eventData) { }

}

