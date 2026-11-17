namespace UnityEngine.UIElements;

internal static class FilterFunctionDefinitionUtils
{
	public delegate ComputeRequiredMarginsDelegate
	{

		public ComputeRequiredMarginsDelegate(object object, nint method) { }

		public virtual PostProcessingMargins Invoke(FilterFunction func) { }

	}

	private static FilterFunctionDefinition s_BlurDef; //Field offset: 0x0
	private static FilterFunctionDefinition s_TintDef; //Field offset: 0x8
	private static FilterFunctionDefinition s_OpacityDef; //Field offset: 0x10
	private static FilterFunctionDefinition s_InvertDef; //Field offset: 0x18
	private static FilterFunctionDefinition s_GrayscaleDef; //Field offset: 0x20
	private static FilterFunctionDefinition s_SepiaDef; //Field offset: 0x28
	private static FilterFunctionDefinition s_ContrastDef; //Field offset: 0x30
	private static FilterFunctionDefinition s_HueRotateDef; //Field offset: 0x38

	private static void ApplyBlurSettings(MaterialPropertyBlock mpb, FilterPassContext context) { }

	private static void ApplySettings(MaterialPropertyBlock mpb, FilterPassContext context) { }

	private static PostProcessingMargins ComputeHorizontalBlurMargins(FilterFunction func) { }

	private static PostProcessingMargins ComputeVerticalBlurMargins(FilterFunction func) { }

	private static FilterFunctionDefinition CreateBlurFilterFunctionDefinition() { }

	private static FilterFunctionDefinition CreateColorEffectFilterFunctionDefinition(FilterFunctionType filterType) { }

	public static FilterFunctionDefinition GetBuiltinDefinition(FilterFunctionType type) { }

	public static string GetBuiltinFilterName(FilterFunctionType type) { }

}

