namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/World Document Raycaster (UI Toolkit)")]
public class WorldDocumentRaycaster : BaseRaycaster
{
	[SerializeField]
	private Camera m_EventCamera; //Field offset: 0x28

	public Camera camera
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Camera eventCamera
	{
		 get { } //Length: 8
	}

	public WorldDocumentRaycaster() { }

	public Camera get_camera() { }

	public override Camera get_eventCamera() { }

	protected virtual bool GetWorldRay(PointerEventData eventData, out Ray worldRay, out float maxDistance, out int layerMask) { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	public void set_camera(Camera value) { }

}

