namespace UnityEngine.UIElements;

internal static class ComputedTransitionUtils
{
	internal class PropertyBag
	{
		private class RenderTextureProperty
		{
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 8
			}

			public RenderTextureProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override RenderTexture GetValue(ref Background container) { }

			public override void SetValue(ref Background container, RenderTexture value) { }

		}

		private class SpriteProperty
		{
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 8
			}

			public SpriteProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Sprite GetValue(ref Background container) { }

			public override void SetValue(ref Background container, Sprite value) { }

		}

		private class TextureProperty
		{
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 8
			}

			public TextureProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Texture2D GetValue(ref Background container) { }

			public override void SetValue(ref Background container, Texture2D value) { }

		}

		private enum Unit : int
		{
			Degree = null,
			Gradian = null,
			Radian = null,
			Turn = null,
			None = null,
		}


		public PropertyBag() { }

	}

	private static readonly ComputedTransitionProperty[] k_EmptyTransitions; //Field offset: 0x0
	private static List<ComputedTransitionProperty> s_ComputedTransitionsBuffer; //Field offset: 0x8

	private static ComputedTransitionUtils() { }

	private static void ComputeTransitionPropertyData(ref ComputedStyle computedStyle, List<ComputedTransitionProperty> outData) { }

	private static Func<float, float> ConvertTransitionFunction(EasingMode mode) { }

	private static int ConvertTransitionTime(TimeValue time) { }

	private static ComputedTransitionProperty[] GetOrComputeTransitionPropertyData(ref ComputedStyle computedStyle) { }

	private static int GetTransitionHashCode(ref ComputedStyle cs) { }

	internal static bool GetTransitionProperty(ComputedTransitionProperty[] computedTransitions, StylePropertyId id, out ComputedTransitionProperty result) { }

	private static T GetWrappingTransitionData(ReadOnlySpan<T> list, int i, T defaultValue) { }

	internal static bool HasTransitionProperty(ComputedTransitionProperty[] computedTransitions, StylePropertyId id) { }

	internal static bool SameTransitionProperty(ref ComputedStyle x, ref ComputedStyle y) { }

	private static bool SameTransitionProperty(ReadOnlySpan<StylePropertyId> a, ReadOnlySpan<StylePropertyId> b) { }

	private static bool SameTransitionProperty(ReadOnlySpan<TimeValue> a, ReadOnlySpan<TimeValue> b) { }

	internal static void UpdateComputedTransitions(ref ComputedStyle computedStyle, out ComputedTransitionProperty[] computedTransitions) { }

}

