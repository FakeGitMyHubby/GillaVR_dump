namespace UnityEngine.Rendering;

internal class ProbeVolumeRuntimeResources : IEquatable<FixedList32Bytes<T>>, T
{
	private int m_Version; //Field offset: 0x10
	public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x18
	public ComputeShader probeVolumeUploadDataCS; //Field offset: 0x20
	public ComputeShader probeVolumeUploadDataL2CS; //Field offset: 0x28

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeRuntimeResources() { }

	public int get_version() { }

}

