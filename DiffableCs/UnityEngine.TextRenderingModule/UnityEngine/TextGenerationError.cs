namespace UnityEngine;

[Flags]
internal enum TextGenerationError : int
{
	None = null,
	CustomSizeOnNonDynamicFont = null,
	CustomStyleOnNonDynamicFont = null,
	NoFont = null,
}

