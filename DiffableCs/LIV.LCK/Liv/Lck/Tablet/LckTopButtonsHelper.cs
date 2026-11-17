namespace Liv.Lck.Tablet;

public class LckTopButtonsHelper : MonoBehaviour, T
{
	[SerializeField]
	private LckToggle _cameraToggle; //Field offset: 0x20
	[SerializeField]
	private LckToggle _streamToggle; //Field offset: 0x28
	[SerializeField]
	private LckToggle _echoToggle; //Field offset: 0x30

	public LckTopButtonsHelper() { }

	public void HideButtons() { }

	public void SetCameraPageVisualsManually() { }

	public void ShowButtons() { }

}

