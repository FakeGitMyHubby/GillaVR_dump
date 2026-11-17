namespace Fusion;

public static class FusionScalableIMGUI
{
	private static GUISkin _scalableSkin; //Field offset: 0x0

	public static GUISkin GetScaledSkin(GUISkin baseSkin, out float height, out float width, out int padding, out int margin, out float boxLeft) { }

	private static void InitializedGUIStyles(GUISkin baseSkin) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStaticFields() { }

	public static ValueTuple<float, float, int, int, float> ScaleGuiSkinToScreenHeight() { }

}

