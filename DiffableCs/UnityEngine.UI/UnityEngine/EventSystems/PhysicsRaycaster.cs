namespace UnityEngine.EventSystems;

[AddComponentMenu("Event/Physics Raycaster")]
[RequireComponent(typeof(Camera))]
[UGUIHelpURL("PhysicsRaycaster")]
public class PhysicsRaycaster : BaseRaycaster
{
	[Obsolete("Mode is no longer needed on input module as it handles both mouse and keyboard simultaneously.", False)]
	public enum InputMode : int
	{
		Mouse = null,
		Buttons = null,
	}

	protected const int kNoEventMaskSet = null; //Field offset: 0x0
	protected Camera m_EventCamera; //Field offset: 0x28
	[SerializeField]
	protected LayerMask m_EventMask; //Field offset: 0x30
	[SerializeField]
	protected int m_MaxRayIntersections; //Field offset: 0x34
	protected int m_LastMaxRayIntersections; //Field offset: 0x38
	private RaycastHit[] m_Hits; //Field offset: 0x40

	public virtual int depth
	{
		 get { } //Length: 176
	}

	public override Camera eventCamera
	{
		 get { } //Length: 228
	}

	public LayerMask eventMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int finalEventMask
	{
		 get { } //Length: 180
	}

	public int maxRayIntersections
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected PhysicsRaycaster() { }

	protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane) { }

	public virtual int get_depth() { }

	public override Camera get_eventCamera() { }

	public LayerMask get_eventMask() { }

	public int get_finalEventMask() { }

	public int get_maxRayIntersections() { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	public void set_eventMask(LayerMask value) { }

	public void set_maxRayIntersections(int value) { }

}

