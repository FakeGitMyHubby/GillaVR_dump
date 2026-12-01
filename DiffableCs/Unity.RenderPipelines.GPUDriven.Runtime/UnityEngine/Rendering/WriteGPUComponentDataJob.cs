namespace UnityEngine.Rendering;

internal struct WriteGPUComponentDataJob : List<SerializedBinding>
{
	public NativeArray<JaggedJobRange> JobRanges; //Field offset: 0x0
	public int ComponentOffsetInBytes; //Field offset: 0x10
	public JaggedSpan<byte> JaggedInstanceData; //Field offset: 0x18
	public NativeArray<byte> UploadBuffer; //Field offset: 0x38

	public void Execute(int jobIndex) { }

}

