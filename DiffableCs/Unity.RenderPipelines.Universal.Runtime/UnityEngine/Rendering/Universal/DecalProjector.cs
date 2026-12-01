namespace UnityEngine.Rendering.Universal;

public class DecalProjector : MonoBehaviour, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(PassData data, RasterGraphContext rgContext) { }

	}

	internal delegate DecalProjectorAction
	{

		public DecalProjectorAction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(DecalProjector decalProjector, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(DecalProjector decalProjector) { }

	}

	private static DecalProjectorAction onDecalAdd; //Field offset: 0x0
	private static DecalProjectorAction onDecalRemove; //Field offset: 0x8
	private static DecalProjectorAction onDecalPropertyChange; //Field offset: 0x10
	private static Action onAllDecalPropertyChange; //Field offset: 0x18
	private static DecalProjectorAction onDecalMaterialChange; //Field offset: 0x20
	private static Material <defaultMaterial>k__BackingField; //Field offset: 0x28
	private DecalEntity <decalEntity>k__BackingField; //Field offset: 0x20
	private Material m_Material; //Field offset: 0x28
	private float m_DrawDistance; //Field offset: 0x30
	private float m_FadeScale; //Field offset: 0x34
	private float m_StartAngleFade; //Field offset: 0x38
	private float m_EndAngleFade; //Field offset: 0x3C
	private Vector2 m_UVScale; //Field offset: 0x40
	private Vector2 m_UVBias; //Field offset: 0x48
	private RenderingLayerMask m_RenderingLayerMask; //Field offset: 0x50
	private DecalScaleMode m_ScaleMode; //Field offset: 0x54
	internal Vector3 m_Offset; //Field offset: 0x58
	internal Vector3 m_Size; //Field offset: 0x64
	private float m_FadeFactor; //Field offset: 0x70
	private Material m_OldMaterial; //Field offset: 0x78
	private float m_OldDrawDistance; //Field offset: 0x80
	private float m_OldFadeScale; //Field offset: 0x84
	private float m_OldStartAngleFade; //Field offset: 0x88
	private float m_OldEndAngleFade; //Field offset: 0x8C
	private Vector2 m_OldUVScale; //Field offset: 0x90
	private Vector2 m_OldUVBias; //Field offset: 0x98
	private DecalScaleMode m_OldScaleMode; //Field offset: 0xA0
	private Vector3 m_OldOffset; //Field offset: 0xA4
	private Vector3 m_OldSize; //Field offset: 0xB0
	private float m_OldFadeFactor; //Field offset: 0xBC
	private Version version; //Field offset: 0xC0
	private uint m_DecalLayerMask; //Field offset: 0xC4

	internal static event Action onAllDecalPropertyChange
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	internal static event DecalProjectorAction onDecalAdd
	{
		 add { } //Length: 184
		 remove { } //Length: 184
	}

	internal static event DecalProjectorAction onDecalMaterialChange
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	internal static event DecalProjectorAction onDecalPropertyChange
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	internal static event DecalProjectorAction onDecalRemove
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	internal DecalEntity decalEntity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Vector3 decalOffset
	{
		 get { } //Length: 16
	}

	internal Vector3 decalSize
	{
		 get { } //Length: 12
	}

	internal static Material defaultMaterial
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public float drawDistance
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	internal Vector3 effectiveScale
	{
		 get { } //Length: 108
	}

	public float endAngleFade
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public float fadeFactor
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public float fadeScale
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	internal static bool isSupported
	{
		 get { } //Length: 80
	}

	public Material material
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public Vector3 pivot
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public RenderingLayerMask renderingLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DecalScaleMode scaleMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector3 size
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float startAngleFade
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public Vector2 uvBias
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 uvScale
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Vector4 uvScaleBias
	{
		 get { } //Length: 12
	}

	public DecalProjector() { }

	internal static void add_onAllDecalPropertyChange(Action value) { }

	internal static void add_onDecalAdd(DecalProjectorAction value) { }

	internal static void add_onDecalMaterialChange(DecalProjectorAction value) { }

	internal static void add_onDecalPropertyChange(DecalProjectorAction value) { }

	internal static void add_onDecalRemove(DecalProjectorAction value) { }

	internal DecalEntity get_decalEntity() { }

	internal Vector3 get_decalOffset() { }

	internal Vector3 get_decalSize() { }

	internal static Material get_defaultMaterial() { }

	public float get_drawDistance() { }

	internal Vector3 get_effectiveScale() { }

	public float get_endAngleFade() { }

	public float get_fadeFactor() { }

	public float get_fadeScale() { }

	internal static bool get_isSupported() { }

	public Material get_material() { }

	public Vector3 get_pivot() { }

	public RenderingLayerMask get_renderingLayerMask() { }

	public DecalScaleMode get_scaleMode() { }

	public Vector3 get_size() { }

	public float get_startAngleFade() { }

	public Vector2 get_uvBias() { }

	public Vector2 get_uvScale() { }

	internal Vector4 get_uvScaleBias() { }

	private void InitMaterial() { }

	public bool IsValid() { }

	private void OnDidApplyAnimationProperties() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal void OnValidate() { }

	internal static void remove_onAllDecalPropertyChange(Action value) { }

	internal static void remove_onDecalAdd(DecalProjectorAction value) { }

	internal static void remove_onDecalMaterialChange(DecalProjectorAction value) { }

	internal static void remove_onDecalPropertyChange(DecalProjectorAction value) { }

	internal static void remove_onDecalRemove(DecalProjectorAction value) { }

	internal void set_decalEntity(DecalEntity value) { }

	internal static void set_defaultMaterial(Material value) { }

	public void set_drawDistance(float value) { }

	public void set_endAngleFade(float value) { }

	public void set_fadeFactor(float value) { }

	public void set_fadeScale(float value) { }

	public void set_material(Material value) { }

	public void set_pivot(Vector3 value) { }

	public void set_renderingLayerMask(RenderingLayerMask value) { }

	public void set_scaleMode(DecalScaleMode value) { }

	public void set_size(Vector3 value) { }

	public void set_startAngleFade(float value) { }

	public void set_uvBias(Vector2 value) { }

	public void set_uvScale(Vector2 value) { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	internal static void UpdateAllDecalProperties() { }

}

