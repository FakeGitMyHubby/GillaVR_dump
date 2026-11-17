namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Mask", 13)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("Mask")]
public class Mask : UIBehaviour, T, IEnumerable<T>
{
	private RectTransform m_RectTransform; //Field offset: 0x20
	[SerializeField]
	private bool m_ShowMaskGraphic; //Field offset: 0x28
	private Graphic m_Graphic; //Field offset: 0x30
	private Material m_MaskMaterial; //Field offset: 0x38
	private Material m_UnmaskMaterial; //Field offset: 0x40

	public Graphic graphic
	{
		 get { } //Length: 112
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 112
	}

	public bool showMaskGraphic
	{
		 get { } //Length: 8
		 set { } //Length: 176
	}

	protected Mask() { }

	public Graphic get_graphic() { }

	public RectTransform get_rectTransform() { }

	public bool get_showMaskGraphic() { }

	public virtual Material GetModifiedMaterial(Material baseMaterial) { }

	public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	public virtual bool MaskEnabled() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	[Obsolete("Not used anymore.")]
	public virtual void OnSiblingGraphicEnabledDisabled() { }

	public void set_showMaskGraphic(bool value) { }

}

