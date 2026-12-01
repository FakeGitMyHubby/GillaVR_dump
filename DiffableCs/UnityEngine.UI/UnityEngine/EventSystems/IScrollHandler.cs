namespace UnityEngine.EventSystems;

public interface IScrollHandler : NativeArray<T>
{

	public void OnScroll(PointerEventData eventData) { }

}

