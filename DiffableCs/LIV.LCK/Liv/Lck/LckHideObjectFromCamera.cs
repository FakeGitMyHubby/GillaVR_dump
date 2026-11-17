namespace Liv.Lck;

public class LckHideObjectFromCamera : MonoBehaviour
{
	[SerializeField]
	private Camera _targetCamera; //Field offset: 0x20
	[SerializeField]
	private string _hiddenLayerName; //Field offset: 0x28
	private int _hiddenLayer; //Field offset: 0x30
	private int _originalLayer; //Field offset: 0x34
	private bool _dirty; //Field offset: 0x38

	public LckHideObjectFromCamera() { }

	private void BeginCameraRendering(ScriptableRenderContext scriptableRenderContext, Camera cameraBeingRendered) { }

	private void EndCameraRendering(ScriptableRenderContext arg1, Camera cameraBeingRendered) { }

	private void FrameCleanup() { }

	private void HideCanvases(Transform parent) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void SetLayerRecursively(GameObject obj, int newLayer) { }

}

