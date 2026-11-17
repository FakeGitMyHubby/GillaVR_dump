namespace UnityEngine.EventSystems;

public interface IPointerMoveHandler : IEnumerable<TValue>
{

	public void OnPointerMove(PointerEventData eventData) { }

}

