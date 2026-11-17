namespace Liv.Lck.UI;

public class LckMicTogglePermissionHelper : MonoBehaviour
{
	private static int _permissionAskCount; //Field offset: 0x0
	[SerializeField]
	private LCKCameraController _controller; //Field offset: 0x20
	[SerializeField]
	private LckButtonColors _noMicPermissionColors; //Field offset: 0x28
	[SerializeField]
	private Sprite _noMicPermissionIcon; //Field offset: 0x30
	[SerializeField]
	private LckToggle _micLckToggle; //Field offset: 0x38
	[SerializeField]
	private Toggle _micToggle; //Field offset: 0x40
	[SerializeField]
	private Image _micToggleIcon; //Field offset: 0x48
	private bool _hasMicPermission; //Field offset: 0x50

	public LckMicTogglePermissionHelper() { }

	private void CheckForMicPermission(bool toggleValue = null) { }

	private void OnApplicationFocus(bool focus) { }

	internal void PermissionCallbacks_PermissionDenied(string permissionName) { }

	internal void PermissionCallbacks_PermissionGranted(string permissionName) { }

	public void SetMicPermissionOffVisuals() { }

	public void SetMicPermissionOnVisuals() { }

	private void SetToggleIconAlpha(float alpha) { }

	private void Start() { }

	private bool UserSelectedDontShowAgain() { }

}

