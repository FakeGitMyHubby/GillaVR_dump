namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct GPUDrivenMaterialData
{
	private uint data; //Field offset: 0x0

	public bool hasTessellation
	{
		 get { } //Length: 12
	}

	public bool isMotionVectorsPassEnabled
	{
		 get { } //Length: 12
	}

	public bool isTransparent
	{
		 get { } //Length: 12
	}

	public bool supportsCrossFade
	{
		 get { } //Length: 12
	}

	public GPUDrivenMaterialData() { }

	public bool Equals(GPUDrivenMaterialData other) { }

	public bool get_hasTessellation() { }

	public bool get_isMotionVectorsPassEnabled() { }

	public bool get_isTransparent() { }

	public bool get_supportsCrossFade() { }

}

