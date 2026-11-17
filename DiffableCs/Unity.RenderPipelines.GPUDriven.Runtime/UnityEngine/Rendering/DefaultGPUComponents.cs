namespace UnityEngine.Rendering;

internal struct DefaultGPUComponents
{
	public readonly GPUComponentHandle shCoefficients; //Field offset: 0x0
	public readonly GPUComponentHandle lightmapScaleOffset; //Field offset: 0x2
	public readonly GPUComponentHandle objectToWorld; //Field offset: 0x4
	public readonly GPUComponentHandle worldToObject; //Field offset: 0x6
	public readonly GPUComponentHandle matrixPreviousM; //Field offset: 0x8
	public readonly GPUComponentHandle matrixPreviousMI; //Field offset: 0xA
	public readonly GPUComponentHandle rendererUserValues; //Field offset: 0xC
	public readonly GPUComponentHandle boundingSphere; //Field offset: 0xE
	public readonly NativeArray<GPUComponentHandle> speedTreeWind; //Field offset: 0x10
	public readonly NativeArray<GPUComponentHandle> speedTreeWindHistory; //Field offset: 0x20
	public readonly GPUComponentSet requiredComponentSet; //Field offset: 0x30
	public readonly GPUComponentSet lightProbesComponentSet; //Field offset: 0x38
	public readonly GPUComponentSet speedTreeComponentSet; //Field offset: 0x40
	public readonly GPUComponentSet defaultGOComponentSet; //Field offset: 0x48
	public readonly GPUComponentSet defaultSpeedTreeComponentSet; //Field offset: 0x50
	public readonly GPUArchetypeHandle defaultGOArchetype; //Field offset: 0x58

	public DefaultGPUComponents(ref GPUArchetypeManager archetypeManager, bool enableBoundingSpheresInstanceData) { }

	public void Dispose() { }

}

