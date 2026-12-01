namespace UnityEngine.Rendering.Universal;

public class URPDefaultVolumeProfileSettings : KeyValuePair<PlayerRef, __Canon>, T
{
	internal enum Version : int
	{
		Initial = null,
	}

	private Version m_Version; //Field offset: 0x10
	private VolumeProfile m_VolumeProfile; //Field offset: 0x18

	public int version
	{
		 get { } //Length: 8
	}

	public VolumeProfile volumeProfile
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public URPDefaultVolumeProfileSettings() { }

	public int get_version() { }

	public VolumeProfile get_volumeProfile() { }

	public void set_volumeProfile(VolumeProfile value) { }

}

