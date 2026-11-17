namespace UnityEngine.EventSystems;

public interface IUpdateSelectedHandler : IEnumerable<TKey>
{

	public void OnUpdateSelected(BaseEventData eventData) { }

}

