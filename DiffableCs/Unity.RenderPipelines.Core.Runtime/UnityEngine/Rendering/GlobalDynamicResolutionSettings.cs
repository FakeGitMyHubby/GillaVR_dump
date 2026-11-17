namespace UnityEngine.Rendering;

public struct GlobalDynamicResolutionSettings
{
	public bool enabled; //Field offset: 0x0
	public bool useMipBias; //Field offset: 0x1
	[Obsolete("Obsolete, use advancedUpscalerNames list instead.")]
	public List<AdvancedUpscalers> advancedUpscalersByPriority; //Field offset: 0x8
	public List<string> advancedUpscalerNames; //Field offset: 0x10
	public uint DLSSPerfQualitySetting; //Field offset: 0x18
	public UpsamplerScheduleType DLSSInjectionPoint; //Field offset: 0x1C
	public UpsamplerScheduleType TAAUInjectionPoint; //Field offset: 0x20
	public UpsamplerScheduleType STPInjectionPoint; //Field offset: 0x24
	public UpsamplerScheduleType defaultInjectionPoint; //Field offset: 0x28
	public bool DLSSUseOptimalSettings; //Field offset: 0x2C
	[Range(0, 1)]
	public float DLSSSharpness; //Field offset: 0x30
	public uint DLSSRenderPresetForQuality; //Field offset: 0x34
	public uint DLSSRenderPresetForBalanced; //Field offset: 0x38
	public uint DLSSRenderPresetForPerformance; //Field offset: 0x3C
	public uint DLSSRenderPresetForUltraPerformance; //Field offset: 0x40
	public uint DLSSRenderPresetForDLAA; //Field offset: 0x44
	public bool FSR2EnableSharpness; //Field offset: 0x48
	[Range(0, 1)]
	public float FSR2Sharpness; //Field offset: 0x4C
	public bool FSR2UseOptimalSettings; //Field offset: 0x50
	public uint FSR2QualitySetting; //Field offset: 0x54
	public UpsamplerScheduleType FSR2InjectionPoint; //Field offset: 0x58
	public bool fsrOverrideSharpness; //Field offset: 0x5C
	[Range(0, 1)]
	public float fsrSharpness; //Field offset: 0x60
	public float maxPercentage; //Field offset: 0x64
	public float minPercentage; //Field offset: 0x68
	public DynamicResolutionType dynResType; //Field offset: 0x6C
	public DynamicResUpscaleFilter upsampleFilter; //Field offset: 0x6D
	public bool forceResolution; //Field offset: 0x6E
	public float forcedPercentage; //Field offset: 0x70
	public float lowResTransparencyMinimumThreshold; //Field offset: 0x74
	public float rayTracingHalfResThreshold; //Field offset: 0x78
	public float lowResSSGIMinimumThreshold; //Field offset: 0x7C
	public float lowResVolumetricCloudsMinimumThreshold; //Field offset: 0x80
	[Obsolete("Obsolete, used only for data migration. Use the advancedUpscalersByPriority list instead to add the proper supported advanced upscaler by priority. #from(2023.3)", True)]
	public bool enableDLSS; //Field offset: 0x84

	public static GlobalDynamicResolutionSettings NewDefault() { }

}

