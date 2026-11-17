namespace UnityEngine.Rendering.Universal;

internal abstract class PostProcessPass : ScriptableRenderPass, AlignOfHelper<InternalLODGroupSettings>
{
	private VolumeStack m_VolumeStackOverride; //Field offset: 0x60

	public VolumeStack volumeStack
	{
		 get { } //Length: 108
	}

	public VolumeStack volumeStackOverride
	{
		 set { } //Length: 8
	}

	protected PostProcessPass() { }

	public abstract void Dispose() { }

	public VolumeStack get_volumeStack() { }

	public void set_volumeStackOverride(VolumeStack value) { }

}

