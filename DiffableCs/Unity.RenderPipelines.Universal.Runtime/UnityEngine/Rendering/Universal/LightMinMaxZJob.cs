namespace UnityEngine.Rendering.Universal;

[BurstCompile]
internal struct LightMinMaxZJob : AlignOfHelper<Vector3>
{
	public Fixed2<float4x4> worldToViews; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<VisibleLight> lights; //Field offset: 0x80
	public NativeArray<float2> minMaxZs; //Field offset: 0x90

	public void Execute(int index) { }

}

