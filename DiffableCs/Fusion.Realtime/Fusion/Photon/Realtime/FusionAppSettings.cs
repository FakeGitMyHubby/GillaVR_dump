namespace Fusion.Photon.Realtime;

public class FusionAppSettings : AppSettings
{
	public EncryptionMode encryptionMode; //Field offset: 0x84
	public int emptyRoomTtl; //Field offset: 0x88

	public FusionAppSettings() { }

	public FusionAppSettings CopyTo(FusionAppSettings target) { }

	public FusionAppSettings GetCopy() { }

	public override string ToString() { }

}

