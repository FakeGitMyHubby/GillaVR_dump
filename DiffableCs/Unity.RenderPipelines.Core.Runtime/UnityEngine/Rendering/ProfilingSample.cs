namespace UnityEngine.Rendering;

[IgnoredByDeepProfiler]
[Obsolete("Please use ProfilingScope. #from(2021.1)")]
public struct ProfilingSample : T8
{
	private readonly CommandBuffer m_Cmd; //Field offset: 0x0
	private readonly string m_Name; //Field offset: 0x8
	private bool m_Disposed; //Field offset: 0x10
	private CustomSampler m_Sampler; //Field offset: 0x18

	public ProfilingSample(CommandBuffer cmd, string name, CustomSampler sampler = null) { }

	public ProfilingSample(CommandBuffer cmd, string format, object arg) { }

	public ProfilingSample(CommandBuffer cmd, string format, object[] args) { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

}

