namespace Fusion;

public class InterpolatedErrorCorrectionSettings
{
	public float MinRate; //Field offset: 0x10
	public float MaxRate; //Field offset: 0x14
	public float PosBlendStart; //Field offset: 0x18
	public float PosBlendEnd; //Field offset: 0x1C
	public float PosMinCorrection; //Field offset: 0x20
	public float PosTeleportDistance; //Field offset: 0x24
	public float RotBlendStart; //Field offset: 0x28
	public float RotBlendEnd; //Field offset: 0x2C
	public float RotTeleportRadians; //Field offset: 0x30

	public InterpolatedErrorCorrectionSettings() { }

}

