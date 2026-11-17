namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/Renderer.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public class Renderer : Component
{

	internal bool allowGPUDrivenRendering
	{
		 set { } //Length: 128
	}

	[NativeProperty("IsDynamicOccludee")]
	public bool allowOcclusionWhenDynamic
	{
		 set { } //Length: 128
	}

	public Bounds bounds
	{
		[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = True)]
		 get { } //Length: 164
	}

	public bool enabled
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool forceRenderingOff
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool isPartOfStaticBatch
	{
		[NativeName("IsPartOfStaticBatch")]
		 get { } //Length: 120
	}

	public int lightmapIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector4 lightmapScaleOffset
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public LightProbeUsage lightProbeUsage
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Bounds localBounds
	{
		[FreeFunction(Name = "RendererScripting::GetLocalBounds", HasExplicitThis = True)]
		 get { } //Length: 164
		[NativeName("SetLocalAABB")]
		 set { } //Length: 128
	}

	public Matrix4x4 localToWorldMatrix
	{
		 get { } //Length: 168
	}

	public Material material
	{
		 get { } //Length: 4
	}

	public Material[] materials
	{
		 get { } //Length: 4
	}

	public bool receiveShadows
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public ReflectionProbeUsage reflectionProbeUsage
	{
		 set { } //Length: 128
	}

	public ShadowCastingMode shadowCastingMode
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Material sharedMaterial
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Material[] sharedMaterials
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal bool smallMeshCulling
	{
		 set { } //Length: 128
	}

	internal int sortingGroupID
	{
		 get { } //Length: 120
	}

	internal int sortingGroupOrder
	{
		 get { } //Length: 120
	}

	public int sortingLayerID
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int sortingOrder
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Renderer() { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterialArray", HasExplicitThis = True)]
	private void CopySharedMaterialArray(out Material[] m) { }

	private static void CopySharedMaterialArray_Injected(nint _unity_self, out Material[] m) { }

	[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = True)]
	public Bounds get_bounds() { }

	private static void get_bounds_Injected(nint _unity_self, out Bounds ret) { }

	public bool get_enabled() { }

	private static bool get_enabled_Injected(nint _unity_self) { }

	public bool get_forceRenderingOff() { }

	private static bool get_forceRenderingOff_Injected(nint _unity_self) { }

	[NativeName("IsPartOfStaticBatch")]
	public bool get_isPartOfStaticBatch() { }

	private static bool get_isPartOfStaticBatch_Injected(nint _unity_self) { }

	public int get_lightmapIndex() { }

	public Vector4 get_lightmapScaleOffset() { }

	public LightProbeUsage get_lightProbeUsage() { }

	private static LightProbeUsage get_lightProbeUsage_Injected(nint _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetLocalBounds", HasExplicitThis = True)]
	public Bounds get_localBounds() { }

	private static void get_localBounds_Injected(nint _unity_self, out Bounds ret) { }

	public Matrix4x4 get_localToWorldMatrix() { }

	private static void get_localToWorldMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	public Material get_material() { }

	public Material[] get_materials() { }

	public bool get_receiveShadows() { }

	private static bool get_receiveShadows_Injected(nint _unity_self) { }

	public ShadowCastingMode get_shadowCastingMode() { }

	private static ShadowCastingMode get_shadowCastingMode_Injected(nint _unity_self) { }

	public Material get_sharedMaterial() { }

	public Material[] get_sharedMaterials() { }

	internal int get_sortingGroupID() { }

	private static int get_sortingGroupID_Injected(nint _unity_self) { }

	internal int get_sortingGroupOrder() { }

	private static int get_sortingGroupOrder_Injected(nint _unity_self) { }

	public int get_sortingLayerID() { }

	private static int get_sortingLayerID_Injected(nint _unity_self) { }

	public int get_sortingOrder() { }

	private static int get_sortingOrder_Injected(nint _unity_self) { }

	[NativeName("GetLightmapIndexInt")]
	private int GetLightmapIndex(LightmapType lt) { }

	private static int GetLightmapIndex_Injected(nint _unity_self, LightmapType lt) { }

	[NativeName("GetLightmapST")]
	private Vector4 GetLightmapST(LightmapType lt) { }

	private static void GetLightmapST_Injected(nint _unity_self, LightmapType lt, out Vector4 ret) { }

	[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = True)]
	private Material GetMaterial() { }

	private static nint GetMaterial_Injected(nint _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = True)]
	private Material[] GetMaterialArray() { }

	private static Material[] GetMaterialArray_Injected(nint _unity_self) { }

	private int GetMaterialCount() { }

	private static int GetMaterialCount_Injected(nint _unity_self) { }

	public void GetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }

	public void GetPropertyBlock(MaterialPropertyBlock properties) { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = True)]
	private Material GetSharedMaterial() { }

	private static nint GetSharedMaterial_Injected(nint _unity_self) { }

	[NativeName("GetMaterialArray")]
	private Material[] GetSharedMaterialArray() { }

	private static Material[] GetSharedMaterialArray_Injected(nint _unity_self) { }

	public void GetSharedMaterials(List<Material> m) { }

	[FreeFunction(Name = "RendererScripting::GetPropertyBlock", HasExplicitThis = True)]
	internal void Internal_GetPropertyBlock(MaterialPropertyBlock dest) { }

	private static void Internal_GetPropertyBlock_Injected(nint _unity_self, nint dest) { }

	[FreeFunction(Name = "RendererScripting::GetPropertyBlockMaterialIndex", HasExplicitThis = True)]
	internal void Internal_GetPropertyBlockMaterialIndex(MaterialPropertyBlock dest, int materialIndex) { }

	private static void Internal_GetPropertyBlockMaterialIndex_Injected(nint _unity_self, nint dest, int materialIndex) { }

	[FreeFunction(Name = "RendererScripting::SetPropertyBlock", HasExplicitThis = True)]
	internal void Internal_SetPropertyBlock(MaterialPropertyBlock properties) { }

	private static void Internal_SetPropertyBlock_Injected(nint _unity_self, nint properties) { }

	[FreeFunction(Name = "RendererScripting::SetPropertyBlockMaterialIndex", HasExplicitThis = True)]
	internal void Internal_SetPropertyBlockMaterialIndex(MaterialPropertyBlock properties, int materialIndex) { }

	private static void Internal_SetPropertyBlockMaterialIndex_Injected(nint _unity_self, nint properties, int materialIndex) { }

	internal void set_allowGPUDrivenRendering(bool value) { }

	private static void set_allowGPUDrivenRendering_Injected(nint _unity_self, bool value) { }

	public void set_allowOcclusionWhenDynamic(bool value) { }

	private static void set_allowOcclusionWhenDynamic_Injected(nint _unity_self, bool value) { }

	public void set_enabled(bool value) { }

	private static void set_enabled_Injected(nint _unity_self, bool value) { }

	public void set_forceRenderingOff(bool value) { }

	private static void set_forceRenderingOff_Injected(nint _unity_self, bool value) { }

	public void set_lightmapIndex(int value) { }

	public void set_lightmapScaleOffset(Vector4 value) { }

	public void set_lightProbeUsage(LightProbeUsage value) { }

	private static void set_lightProbeUsage_Injected(nint _unity_self, LightProbeUsage value) { }

	[NativeName("SetLocalAABB")]
	public void set_localBounds(Bounds value) { }

	private static void set_localBounds_Injected(nint _unity_self, in Bounds value) { }

	public void set_receiveShadows(bool value) { }

	private static void set_receiveShadows_Injected(nint _unity_self, bool value) { }

	public void set_reflectionProbeUsage(ReflectionProbeUsage value) { }

	private static void set_reflectionProbeUsage_Injected(nint _unity_self, ReflectionProbeUsage value) { }

	public void set_shadowCastingMode(ShadowCastingMode value) { }

	private static void set_shadowCastingMode_Injected(nint _unity_self, ShadowCastingMode value) { }

	public void set_sharedMaterial(Material value) { }

	public void set_sharedMaterials(Material[] value) { }

	internal void set_smallMeshCulling(bool value) { }

	private static void set_smallMeshCulling_Injected(nint _unity_self, bool value) { }

	public void set_sortingLayerID(int value) { }

	private static void set_sortingLayerID_Injected(nint _unity_self, int value) { }

	public void set_sortingOrder(int value) { }

	private static void set_sortingOrder_Injected(nint _unity_self, int value) { }

	[NativeName("SetLightmapIndexInt")]
	private void SetLightmapIndex(int index, LightmapType lt) { }

	private static void SetLightmapIndex_Injected(nint _unity_self, int index, LightmapType lt) { }

	[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = True)]
	private void SetMaterial(Material m) { }

	private static void SetMaterial_Injected(nint _unity_self, nint m) { }

	private void SetMaterialArray(Material[] m) { }

	[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = True)]
	private void SetMaterialArray(Material[] m, int length) { }

	private static void SetMaterialArray_Injected(nint _unity_self, Material[] m, int length) { }

	public void SetPropertyBlock(MaterialPropertyBlock properties) { }

	public void SetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }

	[FreeFunction(Name = "RendererScripting::SetStaticLightmapST", HasExplicitThis = True)]
	private void SetStaticLightmapST(Vector4 st) { }

	private static void SetStaticLightmapST_Injected(nint _unity_self, in Vector4 st) { }

}

