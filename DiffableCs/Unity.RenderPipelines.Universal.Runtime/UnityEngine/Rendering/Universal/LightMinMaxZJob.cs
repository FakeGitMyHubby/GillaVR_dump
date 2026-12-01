namespace UnityEngine.Rendering.Universal;

internal struct LightMinMaxZJob : T
{
	public Fixed2<float4x4> worldToViews; //Field offset: 0x0
	public NativeArray<VisibleLight> lights; //Field offset: 0x80
	public NativeArray<float2> minMaxZs; //Field offset: 0x90

	public void Execute(int index) { }

}

