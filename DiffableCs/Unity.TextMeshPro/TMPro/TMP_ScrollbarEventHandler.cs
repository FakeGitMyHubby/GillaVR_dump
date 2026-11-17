namespace TMPro;

[TMPHelpURL("index")]
public class TMP_ScrollbarEventHandler : MonoBehaviour, Func<TInstance, IAsyncResult, TResult>, T, Func<List<FilterFunction>, List<FilterFunction>, bool>, T
{
	public bool isSelected; //Field offset: 0x20

	public TMP_ScrollbarEventHandler() { }

	public void OnDeselect(BaseEventData eventData) { }

	public void OnPointerClick(PointerEventData eventData) { }

	public void OnSelect(BaseEventData eventData) { }

}

