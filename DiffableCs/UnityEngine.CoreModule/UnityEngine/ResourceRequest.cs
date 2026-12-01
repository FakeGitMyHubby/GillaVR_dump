namespace UnityEngine;

public class ResourceRequest : AsyncOperation
{
	public struct State
	{
		private int s0; //Field offset: 0x0
		private int s1; //Field offset: 0x4
		private int s2; //Field offset: 0x8
		private int s3; //Field offset: 0xC

	}

	internal string m_Path; //Field offset: 0x20
	internal Type m_Type; //Field offset: 0x28

	public Object asset
	{
		 get { } //Length: 12
	}

	protected ResourceRequest(nint ptr) { }

	public Object get_asset() { }

	protected virtual Object GetResult() { }

}

