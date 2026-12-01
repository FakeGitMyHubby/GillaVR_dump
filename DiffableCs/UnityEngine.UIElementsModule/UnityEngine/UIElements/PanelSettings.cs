namespace UnityEngine.UIElements;

public class PanelSettings : ScriptableObject
{
	private static class <>O
	{
		public static CreateRuntimePanelDelegate <0>__Create; //Field offset: 0x0

	}

	private class RuntimePanelAccess
	{
		internal enum InputRedirection : int
		{
			AutoSwitch = null,
			Never = null,
			Always = null,
		}

		private readonly PanelSettings m_Settings; //Field offset: 0x10
		private BaseRuntimePanel m_RuntimePanel; //Field offset: 0x18
		private bool <isTransient>k__BackingField; //Field offset: 0x20

		internal bool isInitialized
		{
			 get { } //Length: 16
		}

		internal bool isTransient
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal BaseRuntimePanel panel
		{
			 get { } //Length: 432
		}

		internal RuntimePanelAccess(PanelSettings settings) { }

		private BaseRuntimePanel CreateRelatedRuntimePanel() { }

		internal void DisposePanel() { }

		private void DisposeRelatedPanel() { }

		internal bool get_isInitialized() { }

		internal bool get_isTransient() { }

		internal BaseRuntimePanel get_panel() { }

		internal void MarkPotentiallyEmpty() { }

		internal void set_isTransient(bool value) { }

		internal void SetPanelChangeReceiver() { }

		internal void SetSortingPriority() { }

		internal void SetTargetDisplay() { }

		internal void SetTargetTexture() { }

	}

	private const int k_DefaultSortingOrder = null; //Field offset: 0x0
	private const float k_DefaultScaleValue = null; //Field offset: 0x0
	internal const string k_DefaultStyleSheetPath = null; //Field offset: 0x0
	private const float DefaultDpi = null; //Field offset: 0x0
	private ThemeStyleSheet themeUss; //Field offset: 0x18
	private bool m_DisableNoThemeWarning; //Field offset: 0x20
	private RenderTexture m_TargetTexture; //Field offset: 0x28
	private PanelRenderMode m_RenderMode; //Field offset: 0x30
	private ColliderUpdateMode m_ColliderUpdateMode; //Field offset: 0x34
	private bool m_ColliderIsTrigger; //Field offset: 0x38
	private PanelScaleMode m_ScaleMode; //Field offset: 0x3C
	private float m_ReferenceSpritePixelsPerUnit; //Field offset: 0x40
	private float m_PixelsPerUnit; //Field offset: 0x44
	private float m_Scale; //Field offset: 0x48
	private float m_ReferenceDpi; //Field offset: 0x4C
	private float m_FallbackDpi; //Field offset: 0x50
	private Vector2Int m_ReferenceResolution; //Field offset: 0x54
	private PanelScreenMatchMode m_ScreenMatchMode; //Field offset: 0x5C
	private float m_Match; //Field offset: 0x60
	private float m_SortingOrder; //Field offset: 0x64
	private int m_TargetDisplay; //Field offset: 0x68
	private BindingLogLevel m_BindingLogLevel; //Field offset: 0x6C
	private bool m_ClearDepthStencil; //Field offset: 0x70
	private bool m_ClearColor; //Field offset: 0x71
	private Color m_ColorClearValue; //Field offset: 0x74
	private uint m_VertexBudget; //Field offset: 0x84
	private TextureSlotCount m_TextureSlotCount; //Field offset: 0x88
	private RuntimePanelAccess m_PanelAccess; //Field offset: 0x90
	internal PanelComponentList m_AttachedPanelComponentsList; //Field offset: 0x98
	private DynamicAtlasSettings m_DynamicAtlasSettings; //Field offset: 0xA0
	private Shader m_AtlasBlitShader; //Field offset: 0xA8
	private Shader m_DefaultShader; //Field offset: 0xB0
	private Shader m_RuntimeGaussianBlurShader; //Field offset: 0xB8
	private Shader m_RuntimeColorEffectShader; //Field offset: 0xC0
	private Shader m_SDFShader; //Field offset: 0xC8
	private Shader m_BitmapShader; //Field offset: 0xD0
	private Shader m_SpriteShader; //Field offset: 0xD8
	internal TextAsset m_ICUDataAsset; //Field offset: 0xE0
	public bool forceGammaRendering; //Field offset: 0xE8
	public PanelTextSettings textSettings; //Field offset: 0xF0
	private Rect m_TargetRect; //Field offset: 0xF8
	private float m_ResolvedScale; //Field offset: 0x108
	private StyleSheet m_OldThemeUss; //Field offset: 0x110
	private float <ScreenDPI>k__BackingField; //Field offset: 0x118
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x120
	private Func<Vector2, Vector3> m_AssignedScreenToPanel; //Field offset: 0x128

	public BindingLogLevel bindingLogLevel
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool clearColor
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool clearDepthStencil
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool colliderIsTrigger
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ColliderUpdateMode colliderUpdateMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Color colorClearValue
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float depthClearValue
	{
		 get { } //Length: 12
	}

	internal bool disableNoThemeWarning
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DynamicAtlasSettings dynamicAtlasSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float fallbackDpi
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	internal bool isInitialized
	{
		 get { } //Length: 20
	}

	internal bool isTransient
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public float match
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal BaseRuntimePanel panel
	{
		 get { } //Length: 24
	}

	internal float pixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float referenceDpi
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public Vector2Int referenceResolution
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float referenceSpritePixelsPerUnit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PanelRenderMode renderMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float scale
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PanelScaleMode scaleMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private float ScreenDPI
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PanelScreenMatchMode screenMatchMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float sortingOrder
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public int targetDisplay
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public RenderTexture targetTexture
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public TextureSlotCount textureSlotCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ThemeStyleSheet themeStyleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public uint vertexBudget
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal VisualElement visualTree
	{
		 get { } //Length: 48
	}

	private PanelSettings() { }

	internal void ApplyPanelSettings() { }

	internal void ApplySortingOrder() { }

	private void ApplyThemeStyleSheet(VisualElement root = null) { }

	internal bool AssignICUData() { }

	internal void AttachAndInsertPanelComponentToVisualTree(IPanelComponent panelComponent) { }

	internal void DetachPanelComponent(IPanelComponent panelComponent) { }

	internal void DisposePanel() { }

	public BindingLogLevel get_bindingLogLevel() { }

	public bool get_clearColor() { }

	public bool get_clearDepthStencil() { }

	internal bool get_colliderIsTrigger() { }

	internal ColliderUpdateMode get_colliderUpdateMode() { }

	public Color get_colorClearValue() { }

	public float get_depthClearValue() { }

	internal bool get_disableNoThemeWarning() { }

	public DynamicAtlasSettings get_dynamicAtlasSettings() { }

	public float get_fallbackDpi() { }

	internal bool get_isInitialized() { }

	internal bool get_isTransient() { }

	public float get_match() { }

	internal BaseRuntimePanel get_panel() { }

	internal float get_pixelsPerUnit() { }

	public float get_referenceDpi() { }

	public Vector2Int get_referenceResolution() { }

	public float get_referenceSpritePixelsPerUnit() { }

	public PanelRenderMode get_renderMode() { }

	public float get_scale() { }

	public PanelScaleMode get_scaleMode() { }

	private float get_ScreenDPI() { }

	public PanelScreenMatchMode get_screenMatchMode() { }

	public float get_sortingOrder() { }

	public int get_targetDisplay() { }

	public RenderTexture get_targetTexture() { }

	public TextureSlotCount get_textureSlotCount() { }

	public ThemeStyleSheet get_themeStyleSheet() { }

	public uint get_vertexBudget() { }

	internal VisualElement get_visualTree() { }

	internal Rect GetDisplayRect() { }

	internal IDebugPanelChangeReceiver GetPanelChangeReceiver() { }

	private void InitializeShaders() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reset() { }

	internal float ResolveScale(Rect targetRect, float screenDpi) { }

	public void set_bindingLogLevel(BindingLogLevel value) { }

	public void set_clearColor(bool value) { }

	public void set_clearDepthStencil(bool value) { }

	internal void set_colliderIsTrigger(bool value) { }

	internal void set_colliderUpdateMode(ColliderUpdateMode value) { }

	public void set_colorClearValue(Color value) { }

	internal void set_disableNoThemeWarning(bool value) { }

	public void set_dynamicAtlasSettings(DynamicAtlasSettings value) { }

	public void set_fallbackDpi(float value) { }

	internal void set_isTransient(bool value) { }

	public void set_match(float value) { }

	internal void set_pixelsPerUnit(float value) { }

	public void set_referenceDpi(float value) { }

	public void set_referenceResolution(Vector2Int value) { }

	public void set_referenceSpritePixelsPerUnit(float value) { }

	public void set_renderMode(PanelRenderMode value) { }

	public void set_scale(float value) { }

	public void set_scaleMode(PanelScaleMode value) { }

	private void set_ScreenDPI(float value) { }

	public void set_screenMatchMode(PanelScreenMatchMode value) { }

	public void set_sortingOrder(float value) { }

	public void set_targetDisplay(int value) { }

	public void set_targetTexture(RenderTexture value) { }

	public void set_textureSlotCount(TextureSlotCount value) { }

	public void set_themeStyleSheet(ThemeStyleSheet value) { }

	public void set_vertexBudget(uint value) { }

	public void SetPanelChangeReceiver(IDebugPanelChangeReceiver value) { }

	public void SetScreenToPanelSpaceFunction(Func<Vector2, Vector2> screenToPanelSpaceFunction) { }

	public void SetScreenToPanelSpaceFunction3D(Func<Vector2, Vector3> screenToPanelSpaceFunction) { }

	internal void UpdateScreenDPI() { }

}

