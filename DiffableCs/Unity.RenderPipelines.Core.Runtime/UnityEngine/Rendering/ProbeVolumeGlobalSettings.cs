namespace UnityEngine.Rendering;

internal class ProbeVolumeGlobalSettings : IEquatable<FixedList512Bytes<T>>
{
	private int m_Version; //Field offset: 0x10
	private bool m_ProbeVolumeDisableStreamingAssets; //Field offset: 0x14

	public bool probeVolumeDisableStreamingAssets
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeGlobalSettings() { }

	public bool get_probeVolumeDisableStreamingAssets() { }

	public int get_version() { }

	public void set_probeVolumeDisableStreamingAssets(bool value) { }

}

