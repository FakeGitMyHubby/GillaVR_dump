namespace UnityEngine.Rendering.Universal;

[BurstCompile]
internal struct ReflectionProbeMinMaxZJob : T
{
	public Fixed2<float4x4> worldToViews; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<VisibleReflectionProbe> reflectionProbes; //Field offset: 0x80
	[ReadOnly]
	public bool reflectionProbeRotation; //Field offset: 0x90
	public NativeArray<float2> minMaxZs; //Field offset: 0x98

	public void Execute(int index) { }

}

