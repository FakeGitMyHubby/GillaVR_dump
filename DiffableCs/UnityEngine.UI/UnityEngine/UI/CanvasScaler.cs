namespace UnityEngine.UI;

public class CanvasScaler : UIBehaviour
{
	public enum AspectMode : int
	{
		None = null,
		WidthControlsHeight = null,
		HeightControlsWidth = null,
		FitInParent = null,
		EnvelopeParent = null,
	}

	public enum ScaleMode : int
	{
		ConstantPixelSize = null,
		ScaleWithScreenSize = null,
		ConstantPhysicalSize = null,
	}

	public enum ScreenMatchMode : int
	{
		MatchWidthOrHeight = null,
		Expand = null,
		Shrink = null,
	}

	private const float kLogBase = null; //Field offset: 0x0
	private ScaleMode m_UiScaleMode; //Field offset: 0x20
	protected float m_ReferencePixelsPerUnit; //Field offset: 0x24
	protected float m_ScaleFactor; //Field offset: 0x28
	protected Vector2 m_ReferenceResolution; //Field offset: 0x2C
	protected ScreenMatchMode m_ScreenMatchMode; //Field offset: 0x34
	protected float m_MatchWidthOrHeight; //Field offset: 0x38
	protected Unit m_PhysicalUnit; //Field offset: 0x3C
	protected float m_FallbackScreenDPI; //Field offset: 0x40
	protected float m_DefaultSpriteDPI; //Field offset: 0x44
	protected float m_DynamicPixelsPerUnit; //Field offset: 0x48
	private Canvas m_Canvas; //Field offset: 0x50
	private float m_PrevScaleFactor; //Field offset: 0x58
	private float m_PrevReferencePixelsPerUnit; //Field offset: 0x5C
	protected bool m_PresetInfoIsWorld; //Field offset: 0x60

	public float defaultSpriteDPI
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public float dynamicPixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float fallbackScreenDPI
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float matchWidthOrHeight
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Unit physicalUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float referencePixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 referenceResolution
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public float scaleFactor
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public ScreenMatchMode screenMatchMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ScaleMode uiScaleMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected CanvasScaler() { }

	private void Canvas_preWillRenderCanvases() { }

	public float get_defaultSpriteDPI() { }

	public float get_dynamicPixelsPerUnit() { }

	public float get_fallbackScreenDPI() { }

	public float get_matchWidthOrHeight() { }

	public Unit get_physicalUnit() { }

	public float get_referencePixelsPerUnit() { }

	public Vector2 get_referenceResolution() { }

	public float get_scaleFactor() { }

	public ScreenMatchMode get_screenMatchMode() { }

	public ScaleMode get_uiScaleMode() { }

	protected virtual void Handle() { }

	protected virtual void HandleConstantPhysicalSize() { }

	protected virtual void HandleConstantPixelSize() { }

	protected virtual void HandleScaleWithScreenSize() { }

	protected virtual void HandleWorldCanvas() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void set_defaultSpriteDPI(float value) { }

	public void set_dynamicPixelsPerUnit(float value) { }

	public void set_fallbackScreenDPI(float value) { }

	public void set_matchWidthOrHeight(float value) { }

	public void set_physicalUnit(Unit value) { }

	public void set_referencePixelsPerUnit(float value) { }

	public void set_referenceResolution(Vector2 value) { }

	public void set_scaleFactor(float value) { }

	public void set_screenMatchMode(ScreenMatchMode value) { }

	public void set_uiScaleMode(ScaleMode value) { }

	protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit) { }

	protected void SetScaleFactor(float scaleFactor) { }

}

