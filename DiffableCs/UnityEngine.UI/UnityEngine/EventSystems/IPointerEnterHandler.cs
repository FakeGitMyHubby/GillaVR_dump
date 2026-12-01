namespace UnityEngine.EventSystems;

public interface IPointerEnterHandler : MouseEventBase<MouseMoveEvent>
{

	public void OnPointerEnter(PointerEventData eventData) { }

}

