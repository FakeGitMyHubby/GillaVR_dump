namespace Fusion.Photon.Realtime;

public class FusionAppSettings : AppSettings
{
	[InlineHelp]
	public EncryptionMode encryptionMode; //Field offset: 0x84
	[InlineHelp]
	public int emptyRoomTtl; //Field offset: 0x88

	public FusionAppSettings() { }

	public FusionAppSettings CopyTo(FusionAppSettings target) { }

	public FusionAppSettings GetCopy() { }

	public override string ToString() { }

}

