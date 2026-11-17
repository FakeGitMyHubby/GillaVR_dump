namespace UnityEngine.EventSystems;

public interface IDropHandler : IEnumerable<TKey>
{

	public void OnDrop(PointerEventData eventData) { }

}

