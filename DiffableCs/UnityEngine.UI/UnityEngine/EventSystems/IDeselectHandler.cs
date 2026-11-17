namespace UnityEngine.EventSystems;

public interface IDeselectHandler : IEnumerable<T>
{

	public void OnDeselect(BaseEventData eventData) { }

}

