namespace UnityEngine.EventSystems;

public interface IPointerDownHandler : MouseEventBase<MouseOutEvent>
{

	public void OnPointerDown(PointerEventData eventData) { }

}

