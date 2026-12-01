namespace UnityEngine.EventSystems;

public interface IMoveHandler : NativeArray<T>
{

	public void OnMove(AxisEventData eventData) { }

}

