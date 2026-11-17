namespace UnityEngine.EventSystems;

public interface ISubmitHandler : IEnumerable<IProperty<TSet>>
{

	public void OnSubmit(BaseEventData eventData) { }

}

