namespace UnityEngine.Rendering;

[Obsolete("BatchRendererGroupGlobals and associated cbuffer are now set automatically by Unity. Setting it manually is no longer necessary or supported. #from(2023.1)")]
public struct BatchRendererGroupGlobals : T
{
	public const string kGlobalsPropertyName = null; //Field offset: 0x0
	public static readonly int kGlobalsPropertyId; //Field offset: 0x0
	public Vector4 ProbesOcclusion; //Field offset: 0x0
	public Vector4 SpecCube0_HDR; //Field offset: 0x10
	public Vector4 SpecCube1_HDR; //Field offset: 0x20
	public SHCoefficients SHCoefficients; //Field offset: 0x30

	public static BatchRendererGroupGlobals Default
	{
		 get { } //Length: 240
	}

	private static BatchRendererGroupGlobals() { }

	public bool Equals(BatchRendererGroupGlobals other) { }

	public override bool Equals(object obj) { }

	public static BatchRendererGroupGlobals get_Default() { }

	public override int GetHashCode() { }

	public static bool op_Equality(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right) { }

	public static bool op_Inequality(BatchRendererGroupGlobals left, BatchRendererGroupGlobals right) { }

}

