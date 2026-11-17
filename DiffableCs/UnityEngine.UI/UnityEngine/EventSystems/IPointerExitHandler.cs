namespace UnityEngine.EventSystems;

public interface IPointerExitHandler : IEnumerable<TValue>
{

	public void OnPointerExit(PointerEventData eventData) { }

}

