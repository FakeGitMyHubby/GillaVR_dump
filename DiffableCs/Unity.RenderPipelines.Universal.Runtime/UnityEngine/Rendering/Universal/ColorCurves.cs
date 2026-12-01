namespace UnityEngine.Rendering.Universal;

public sealed class ColorCurves : VolumeComponent, T
{
	public TextureCurveParameter master; //Field offset: 0x38
	public TextureCurveParameter red; //Field offset: 0x40
	public TextureCurveParameter green; //Field offset: 0x48
	public TextureCurveParameter blue; //Field offset: 0x50
	public TextureCurveParameter hueVsHue; //Field offset: 0x58
	public TextureCurveParameter hueVsSat; //Field offset: 0x60
	public TextureCurveParameter satVsSat; //Field offset: 0x68
	public TextureCurveParameter lumVsSat; //Field offset: 0x70

	public ColorCurves() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

