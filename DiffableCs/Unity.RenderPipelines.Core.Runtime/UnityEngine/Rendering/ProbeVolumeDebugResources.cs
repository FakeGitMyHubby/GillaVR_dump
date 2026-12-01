namespace UnityEngine.Rendering;

internal class ProbeVolumeDebugResources : IEquatable<FixedList4096Bytes<T>>, T
{
	private int m_Version; //Field offset: 0x10
	public Shader probeVolumeDebugShader; //Field offset: 0x18
	public Shader probeVolumeFragmentationDebugShader; //Field offset: 0x20
	public Shader probeVolumeSamplingDebugShader; //Field offset: 0x28
	public Shader probeVolumeOffsetDebugShader; //Field offset: 0x30
	public Mesh probeSamplingDebugMesh; //Field offset: 0x38
	public Texture2D numbersDisplayTex; //Field offset: 0x40

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeDebugResources() { }

	public int get_version() { }

}

