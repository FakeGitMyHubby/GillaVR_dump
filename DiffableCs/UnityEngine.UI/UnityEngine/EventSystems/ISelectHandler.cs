namespace UnityEngine.EventSystems;

public interface ISelectHandler : NativeArray<T>
{

	public void OnSelect(BaseEventData eventData) { }

}

