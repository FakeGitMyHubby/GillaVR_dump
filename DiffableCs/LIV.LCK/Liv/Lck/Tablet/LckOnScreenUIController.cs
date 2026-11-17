namespace Liv.Lck.Tablet;

public class LckOnScreenUIController : MonoBehaviour
{
	[InjectLck]
	private ILckService _lckService; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> _allOnscreenUI; //Field offset: 0x28

	public LckOnScreenUIController() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnNotificationEnded() { }

	public void OnNotificationStarted() { }

	private void OnRecordingStarted(LckResult result) { }

	private void SetAllOnscreenButtonsState(bool state) { }

	private void SetAllOnscreenButtonsToDefaultVisual(List<GameObject> objectList) { }

	private void SetObjectsState(List<GameObject> objectList, bool state) { }

}

