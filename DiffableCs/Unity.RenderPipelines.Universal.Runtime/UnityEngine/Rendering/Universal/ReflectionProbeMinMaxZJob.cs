namespace UnityEngine.Rendering.Universal;

internal struct ReflectionProbeMinMaxZJob : KeyValuePair<PluginContractKey, __Canon>
{
	public Fixed2<float4x4> worldToViews; //Field offset: 0x0
	public NativeArray<VisibleReflectionProbe> reflectionProbes; //Field offset: 0x80
	public bool reflectionProbeRotation; //Field offset: 0x90
	public NativeArray<float2> minMaxZs; //Field offset: 0x98

	public void Execute(int index) { }

}

