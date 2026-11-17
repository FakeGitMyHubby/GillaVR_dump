namespace Fusion.Statistics;

internal static class CanvasCreator
{
	private static readonly Vector2 ReferenceResolution; //Field offset: 0x0
	private static readonly float WorldSpaceWidthInMeters; //Field offset: 0x8

	private static CanvasCreator() { }

	internal static Canvas CreateRootCanvas(string name) { }

	internal static void SetCanvasToScreenSpace(Canvas canvas, CanvasScaler scaler) { }

	internal static void SetCanvasToWorldSpace(Canvas canvas, CanvasScaler scaler) { }

}

