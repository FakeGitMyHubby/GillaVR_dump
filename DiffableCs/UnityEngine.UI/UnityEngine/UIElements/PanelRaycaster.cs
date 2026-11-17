namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Raycaster (UI Toolkit)")]
[UGUIHelpURL("PanelRaycaster")]
public class PanelRaycaster : BaseRaycaster, T
{
	private IRuntimePanel m_Panel; //Field offset: 0x28

	public override Camera eventCamera
	{
		 get { } //Length: 8
	}

	public IPanel panel
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	public override int renderOrderPriority
	{
		 get { } //Length: 396
	}

	private GameObject selectableGameObject
	{
		 get { } //Length: 176
	}

	public override int sortOrderPriority
	{
		 get { } //Length: 252
	}

	public PanelRaycaster() { }

	public override Camera get_eventCamera() { }

	public IPanel get_panel() { }

	public override int get_renderOrderPriority() { }

	private GameObject get_selectableGameObject() { }

	public override int get_sortOrderPriority() { }

	private void OnPanelDestroyed() { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	private void RegisterCallbacks() { }

	public void set_panel(IPanel value) { }

	private void UnregisterCallbacks() { }

}

