namespace UnityEngine.ProBuilder;

internal static class Clipping
{
	public enum Fill : int
	{
		Fit = null,
		Tile = null,
		Stretch = null,
	}


	private static OutCode ComputeOutCode(Rect rect, float x, float y) { }

	internal static bool RectContainsLineSegment(Rect rect, float x0, float y0, float x1, float y1) { }

}

