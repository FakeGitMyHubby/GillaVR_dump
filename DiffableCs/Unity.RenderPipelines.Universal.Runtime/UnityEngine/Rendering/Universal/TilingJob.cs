namespace UnityEngine.Rendering.Universal;

[BurstCompile(FloatMode = 0, DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct TilingJob : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<TaaPassData, RasterGraphContext> <>9__16_0; //Field offset: 0x8
		public static BaseRenderFunc<TaaPassData, RasterGraphContext> <>9__16_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__16_0(TaaPassData data, RasterGraphContext context) { }

		internal void <Render>b__16_1(TaaPassData data, RasterGraphContext context) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass20_0
	{
		public VisibleLight light; //Field offset: 0x0
		public float3 lightPositionVS; //Field offset: 0x90
		public float3 lightDirectionVS; //Field offset: 0x9C
		public float cosHalfAngle; //Field offset: 0xA8
		public float coneHeight; //Field offset: 0xAC

	}

	private static readonly float3[] k_CubePoints; //Field offset: 0x0
	private static readonly int4[] k_CubeLineIndices; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<VisibleLight> lights; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<VisibleReflectionProbe> reflectionProbes; //Field offset: 0x10
	[ReadOnly]
	public bool reflectionProbeRotation; //Field offset: 0x20
	[NativeDisableParallelForRestriction]
	public NativeArray<InclusiveRange> tileRanges; //Field offset: 0x28
	public int itemsPerTile; //Field offset: 0x38
	public int rangesPerItem; //Field offset: 0x3C
	public Fixed2<float4x4> worldToViews; //Field offset: 0x40
	public float2 tileScale; //Field offset: 0xC0
	public float2 tileScaleInv; //Field offset: 0xC8
	public Fixed2<float> viewPlaneBottoms; //Field offset: 0xD0
	public Fixed2<float> viewPlaneTops; //Field offset: 0xD8
	public Fixed2<float4> viewToViewportScaleBiases; //Field offset: 0xE0
	public int2 tileCount; //Field offset: 0x100
	public float near; //Field offset: 0x108
	public bool isOrthographic; //Field offset: 0x10C
	private InclusiveRange m_TileYRange; //Field offset: 0x10E
	private int m_Offset; //Field offset: 0x114
	private int m_ViewIndex; //Field offset: 0x118
	private float2 m_CenterOffset; //Field offset: 0x11C

	private static TilingJob() { }

	[CompilerGenerated]
	internal static bool <TileLight>g__ConicPointIsValid|20_1(float3 p, ref <>c__DisplayClass20_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <TileLight>g__SpherePointIsValid|20_0(float3 p, ref <>c__DisplayClass20_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <TileLightOrthographic>g__SpherePointIsValid|21_0(float3 p, ref <>c__DisplayClass21_0 unnamed_param_1) { }

	private static float3 EvaluateNearConic(float near, float3 o, float3 d, float r, float3 u, float3 v, float theta) { }

	public void Execute(int jobIndex) { }

	private void ExpandOrthographic(float3 positionVS) { }

	private void ExpandRangeOrthographic(ref InclusiveRange range, float xVS) { }

	private void ExpandY(float3 positionVS) { }

	private static float2 FindNearConicTangentTheta(float2 o, float2 d, float r, float2 u, float2 v) { }

	private static float2 FindNearConicYTheta(float near, float3 o, float3 d, float r, float3 u, float3 v, float y) { }

	private static bool GetCircleClipPoints(float3 circleCenter, float3 circleNormal, float circleRadius, float near, out float3 p0, out float3 p1) { }

	private static void GetConeSideTangentPoints(float3 vertex, float3 axis, float cosHalfAngle, float circleRadius, float coneHeight, float range, float3 circleU, float3 circleV, out float3 l1, out float3 l2) { }

	private static void GetProjectedCircleHorizon(float2 center, float radius, float2 U, float2 V, out float2 uv1, out float2 uv2) { }

	private static void GetSphereHorizon(float2 center, float radius, float near, float clipRadius, out float2 p0, out float2 p1) { }

	private static void GetSphereYPlaneHorizon(float3 center, float sphereRadius, float near, float clipRadius, float y, out float3 left, out float3 right) { }

	private static bool IntersectCircleYPlane(float y, float3 circleCenter, float3 circleNormal, float3 circleU, float3 circleV, float circleRadius, out float3 p1, out float3 p2) { }

	private static ValueTuple<float, float> IntersectEllipseLine(float a, float b, float3 line) { }

	private static float square(float x) { }

	private void TileLight(int lightIndex) { }

	private void TileLightOrthographic(int lightIndex) { }

	private void TileReflectionProbe(int index) { }

	private float2 ViewToTileSpace(float3 positionVS) { }

	private float2 ViewToTileSpaceOrthographic(float3 positionVS) { }

}

