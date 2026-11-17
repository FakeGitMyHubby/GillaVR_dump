namespace UnityEngine.Audio;

public struct AudioFormat
{
	private AudioConfiguration m_Config; //Field offset: 0x0

	internal AudioConfiguration audioConfiguration
	{
		[IsReadOnly]
		 get { } //Length: 20
	}

	[IsReadOnly]
	internal AudioConfiguration get_audioConfiguration() { }

}

