namespace UnityEngine.Rendering;

internal static class DelegateHashCodeUtils
{
	public class Uniforms
	{
		private HableCurve parent; //Field offset: 0x10

		public Vector4 curve
		{
			 get { } //Length: 32
		}

		public Vector4 midSegmentA
		{
			 get { } //Length: 64
		}

		public Vector4 midSegmentB
		{
			 get { } //Length: 68
		}

		public Vector4 shoSegmentA
		{
			 get { } //Length: 64
		}

		public Vector4 shoSegmentB
		{
			 get { } //Length: 68
		}

		public Vector4 toeSegmentA
		{
			 get { } //Length: 60
		}

		public Vector4 toeSegmentB
		{
			 get { } //Length: 64
		}

		internal Uniforms(HableCurve parent) { }

		public Vector4 get_curve() { }

		public Vector4 get_midSegmentA() { }

		public Vector4 get_midSegmentB() { }

		public Vector4 get_shoSegmentA() { }

		public Vector4 get_shoSegmentB() { }

		public Vector4 get_toeSegmentA() { }

		public Vector4 get_toeSegmentB() { }

	}

	private static readonly Lazy<Dictionary<int, bool>> s_MethodHashCodeToSkipTargetHashMap; //Field offset: 0x0

	private static DelegateHashCodeUtils() { }

	internal static void ClearCache() { }

	public static int GetFuncHashCode(Delegate del) { }

	internal static int GetTotalCacheCount() { }

}

