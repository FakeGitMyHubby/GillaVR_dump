namespace UnityEngine.XR.OpenXR.API;

public struct UnityXRRenderTextureDesc
{
	public UnityXRRenderTextureFormat colorFormat; //Field offset: 0x0
	public UnityXRTextureData color; //Field offset: 0x8
	public UnityXRDepthTextureFormat depthFormat; //Field offset: 0x18
	public UnityXRTextureData depth; //Field offset: 0x20
	public UnityXRShadingRateFormat shadingRateFormat; //Field offset: 0x30
	public UnityXRTextureData shadingRate; //Field offset: 0x38
	public uint width; //Field offset: 0x48
	public uint height; //Field offset: 0x4C
	public uint textureArrayLength; //Field offset: 0x50
	public uint flags; //Field offset: 0x54

}

