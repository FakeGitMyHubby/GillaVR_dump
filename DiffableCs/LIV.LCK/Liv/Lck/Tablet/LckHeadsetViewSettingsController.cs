namespace Liv.Lck.Tablet;

public class LckHeadsetViewSettingsController : MonoBehaviour
{
	[SerializeField]
	private LckHeadsetCamera _headsetCamera; //Field offset: 0x20
	[Header("Choice Buttons")]
	[SerializeField]
	private LckChoiceButton _eyeChoice; //Field offset: 0x28
	[SerializeField]
	private LckChoiceButton _cropModeChoice; //Field offset: 0x30

	public LckHeadsetViewSettingsController() { }

	private void OnCropModeChanged(int index) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnEyeChanged(int index) { }

	private void SyncVisuals() { }

}

