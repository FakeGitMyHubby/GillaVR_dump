namespace Liv.Lck.Tablet;

public class LckTopButtonsHelper : MonoBehaviour, List<Entry>
{
	private LckToggle _cameraToggle; //Field offset: 0x20
	private LckToggle _streamToggle; //Field offset: 0x28
	private LckToggle _echoToggle; //Field offset: 0x30

	public LckTopButtonsHelper() { }

	public void HideButtons() { }

	public void SetCameraPageVisualsManually() { }

	public void ShowButtons() { }

}

