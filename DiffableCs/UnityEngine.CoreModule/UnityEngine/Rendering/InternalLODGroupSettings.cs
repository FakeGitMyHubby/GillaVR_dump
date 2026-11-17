namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct InternalLODGroupSettings
{
	private byte m_Data; //Field offset: 0x0

	public LODFadeMode fadeMode
	{
		 get { } //Length: 12
	}

	public bool lastLODIsBillboard
	{
		 get { } //Length: 12
	}

	public LODFadeMode get_fadeMode() { }

	public bool get_lastLODIsBillboard() { }

}

