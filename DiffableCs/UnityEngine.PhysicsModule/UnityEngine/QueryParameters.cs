namespace UnityEngine;

public struct QueryParameters
{
	public int layerMask; //Field offset: 0x0
	public bool hitMultipleFaces; //Field offset: 0x4
	public QueryTriggerInteraction hitTriggers; //Field offset: 0x8
	public bool hitBackfaces; //Field offset: 0xC

	public QueryParameters(int layerMask = null, bool hitMultipleFaces = null, QueryTriggerInteraction hitTriggers = null, bool hitBackfaces = null) { }

}

