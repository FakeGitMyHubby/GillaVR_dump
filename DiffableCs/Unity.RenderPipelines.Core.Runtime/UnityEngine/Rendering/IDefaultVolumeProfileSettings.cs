namespace UnityEngine.Rendering;

public interface IDefaultVolumeProfileSettings : IEquatable<ReadOnlyMemory<T>>
{

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public VolumeProfile volumeProfile
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public VolumeProfile get_volumeProfile() { }

	public void set_volumeProfile(VolumeProfile value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

