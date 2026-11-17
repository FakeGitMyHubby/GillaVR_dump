namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StylePropertyAnimationSystem : TValue
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Func<MaterialDefinition, MaterialDefinition, bool> <0>__IsSame; //Field offset: 0x0

	}

	private struct AnimationDataSet`2
	{
		public VisualElement[] elements; //Field offset: 0x0
		public StylePropertyId[] properties; //Field offset: 0x0
		public TTimingData[] timing; //Field offset: 0x0
		public TStyleData[] style; //Field offset: 0x0
		public int count; //Field offset: 0x0
		private Dictionary<ElementPropertyPair, int> indices; //Field offset: 0x0

		private int capacity
		{
			 get { } //Length: 24
			 set { } //Length: 216
		}

		public void Add(VisualElement owner, StylePropertyId prop, TTimingData timingData, TStyleData styleData) { }

		public static AnimationDataSet<TTimingData, TStyleData> Create() { }

		private int get_capacity() { }

		public void GetActivePropertiesForElement(VisualElement ve, List<StylePropertyId> outProperties) { }

		public bool IndexOf(VisualElement ve, StylePropertyId prop, out int index) { }

		private void LocalInit() { }

		public void Remove(int cancelledIndex) { }

		public void RemoveAll(VisualElement ve) { }

		public void RemoveAll() { }

		public void Replace(int index, TTimingData timingData, TStyleData styleData) { }

		private void set_capacity(int value) { }

	}

	private struct ElementPropertyPair
	{
		internal class PropertyBag
		{
			internal class PropertyBag
			{
				internal class PropertyBag
				{
					private class KeywordProperty
					{
						[CompilerGenerated]
						private readonly string <Name>k__BackingField; //Field offset: 0x0
						[CompilerGenerated]
						private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

						public override bool IsReadOnly
						{
							[CompilerGenerated]
							 get { } //Length: 8
						}

						public override string Name
						{
							[CompilerGenerated]
							 get { } //Length: 8
						}

						public KeywordProperty() { }

						[CompilerGenerated]
						public override bool get_IsReadOnly() { }

						[CompilerGenerated]
						public override string get_Name() { }

						public override StyleKeyword GetValue(ref TContainer container) { }

						public override void SetValue(ref TContainer container, StyleKeyword value) { }

					}

					private class ValueProperty
					{
						[CompilerGenerated]
						private readonly string <Name>k__BackingField; //Field offset: 0x18
						[CompilerGenerated]
						private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

						public override bool IsReadOnly
						{
							[CompilerGenerated]
							 get { } //Length: 8
						}

						public override string Name
						{
							[CompilerGenerated]
							 get { } //Length: 8
						}

						public ValueProperty() { }

						[CompilerGenerated]
						public override bool get_IsReadOnly() { }

						[CompilerGenerated]
						public override string get_Name() { }

						public override float GetValue(ref TimeValue container) { }

						public override void SetValue(ref TimeValue container, float value) { }

					}


					public PropertyBag() { }

				}

				private class XProperty
				{
					[CompilerGenerated]
					private readonly string <Name>k__BackingField; //Field offset: 0x18
					[CompilerGenerated]
					private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

					public override bool IsReadOnly
					{
						[CompilerGenerated]
						 get { } //Length: 8
					}

					public override string Name
					{
						[CompilerGenerated]
						 get { } //Length: 8
					}

					public XProperty() { }

					[CompilerGenerated]
					public override bool get_IsReadOnly() { }

					[CompilerGenerated]
					public override string get_Name() { }

					public override Length GetValue(ref TransformOrigin container) { }

					public override void SetValue(ref TransformOrigin container, Length value) { }

				}

				private class YProperty
				{
					[CompilerGenerated]
					private readonly string <Name>k__BackingField; //Field offset: 0x18
					[CompilerGenerated]
					private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

					public override bool IsReadOnly
					{
						[CompilerGenerated]
						 get { } //Length: 8
					}

					public override string Name
					{
						[CompilerGenerated]
						 get { } //Length: 8
					}

					public YProperty() { }

					[CompilerGenerated]
					public override bool get_IsReadOnly() { }

					[CompilerGenerated]
					public override string get_Name() { }

					public override Length GetValue(ref TransformOrigin container) { }

					public override void SetValue(ref TransformOrigin container, Length value) { }

				}


				public PropertyBag() { }

			}

			private class XProperty
			{
				[CompilerGenerated]
				private readonly string <Name>k__BackingField; //Field offset: 0x18
				[CompilerGenerated]
				private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

				public override bool IsReadOnly
				{
					[CompilerGenerated]
					 get { } //Length: 8
				}

				public override string Name
				{
					[CompilerGenerated]
					 get { } //Length: 8
				}

				public XProperty() { }

				[CompilerGenerated]
				public override bool get_IsReadOnly() { }

				[CompilerGenerated]
				public override string get_Name() { }

				public override Length GetValue(ref Translate container) { }

				public override void SetValue(ref Translate container, Length value) { }

			}

			private class YProperty
			{
				[CompilerGenerated]
				private readonly string <Name>k__BackingField; //Field offset: 0x18
				[CompilerGenerated]
				private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

				public override bool IsReadOnly
				{
					[CompilerGenerated]
					 get { } //Length: 8
				}

				public override string Name
				{
					[CompilerGenerated]
					 get { } //Length: 8
				}

				public YProperty() { }

				[CompilerGenerated]
				public override bool get_IsReadOnly() { }

				[CompilerGenerated]
				public override string get_Name() { }

				public override Length GetValue(ref Translate container) { }

				public override void SetValue(ref Translate container, Length value) { }

			}


			public PropertyBag() { }

		}

		public static readonly IEqualityComparer<ElementPropertyPair> Comparer; //Field offset: 0x0
		public readonly VisualElement element; //Field offset: 0x0
		public readonly StylePropertyId property; //Field offset: 0x8

		private static ElementPropertyPair() { }

		public ElementPropertyPair(VisualElement element, StylePropertyId property) { }

	}

	[Flags]
	private enum TransitionState : int
	{
		None = null,
		Running = null,
		Started = null,
		Ended = null,
		Canceled = null,
	}

	private abstract class Values
	{

		protected Values() { }

		public abstract void CancelAllAnimations() { }

		public abstract void CancelAllAnimations(VisualElement ve) { }

		public abstract void CancelAnimation(VisualElement ve, StylePropertyId id) { }

		public abstract void GetAllAnimations(VisualElement ve, List<StylePropertyId> outPropertyIds) { }

		public abstract void Update(double currentTime) { }

		public abstract void UpdateAnimation(VisualElement ve, StylePropertyId id) { }

		protected abstract void UpdateComputedStyle() { }

		protected abstract void UpdateComputedStyle(int i) { }

		protected abstract void UpdateValues() { }

	}

	private abstract class Values`1 : Values
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal Queue<EventBase> <.cctor>b__11_0() { }

		}

		public struct StyleData
		{
			public T startValue; //Field offset: 0x0
			public T endValue; //Field offset: 0x0
			public T reversingAdjustedStartValue; //Field offset: 0x0
			public T currentValue; //Field offset: 0x0

		}

		public struct TimingData
		{
			public double startTime; //Field offset: 0x0
			public float duration; //Field offset: 0x0
			public Func<float, float> easingCurve; //Field offset: 0x0
			public float easedProgress; //Field offset: 0x0
			public float reversingShorteningFactor; //Field offset: 0x0
			public bool isStarted; //Field offset: 0x0
			public float delay; //Field offset: 0x0

		}

		private class TransitionEventsFrameState
		{
			private class EqualityComparer : T
			{

				public EqualityComparer() { }

				public bool Equals(ElementPropertyPair x, ElementPropertyPair y) { }

				public int GetHashCode(ElementPropertyPair obj) { }

			}

			private static readonly ObjectPool<Queue<EventBase>> k_EventQueuePool; //Field offset: 0x0
			public readonly Dictionary<ElementPropertyPair, TransitionState> elementPropertyStateDelta; //Field offset: 0x0
			public readonly Dictionary<ElementPropertyPair, Queue<EventBase>> elementPropertyQueuedEvents; //Field offset: 0x0
			public IPanel panel; //Field offset: 0x0
			private int m_ChangesCount; //Field offset: 0x0

			private static TransitionEventsFrameState() { }

			public TransitionEventsFrameState() { }

			public void Clear() { }

			public static Queue<EventBase> GetPooledQueue() { }

			public void RegisterChange() { }

			public bool StateChanged() { }

			public void UnregisterChange() { }

		}

		private double m_CurrentTime; //Field offset: 0x0
		private TransitionEventsFrameState<T> m_CurrentFrameEventsState; //Field offset: 0x0
		private TransitionEventsFrameState<T> m_NextFrameEventsState; //Field offset: 0x0
		public AnimationDataSet<TimingData<T>, StyleData<T>> running; //Field offset: 0x0
		public AnimationDataSet<EmptyData<T>, T> completed; //Field offset: 0x0

		public bool isEmpty
		{
			 get { } //Length: 20
		}

		public abstract Func<T, T, bool> SameFunc
		{
			 get { } //Length: 0
		}

		protected Values`1() { }

		public sealed override void CancelAllAnimations(VisualElement ve) { }

		public sealed override void CancelAllAnimations() { }

		public sealed override void CancelAnimation(VisualElement ve, StylePropertyId id) { }

		private void ClearEventQueue(ElementPropertyPair epp) { }

		private float ComputeReversingDelay(float delay, float newReversingShorteningFactor) { }

		private float ComputeReversingDuration(float newTransitionDuration, float newReversingShorteningFactor) { }

		private float ComputeReversingShorteningFactor(int oldIndex) { }

		protected virtual bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref T a, ref T b) { }

		protected virtual T Copy(T value) { }

		private void ForceComputedStyleEndValue(int runningIndex) { }

		public bool get_isEmpty() { }

		public abstract Func<T, T, bool> get_SameFunc() { }

		public sealed override void GetAllAnimations(VisualElement ve, List<StylePropertyId> outPropertyIds) { }

		private void ProcessEventQueue() { }

		private void QueueEvent(EventBase evt, ElementPropertyPair epp) { }

		private void QueueTransitionCancelEvent(VisualElement ve, int runningIndex, double panelElapsed) { }

		private void QueueTransitionEndEvent(VisualElement ve, int runningIndex) { }

		private void QueueTransitionRunEvent(VisualElement ve, int runningIndex) { }

		private void QueueTransitionStartEvent(VisualElement ve, int runningIndex) { }

		private void SendTransitionCancelEvent(VisualElement ve, int runningIndex, double panelElapsed) { }

		public bool StartTransition(VisualElement owner, StylePropertyId prop, T startValue, T endValue, float duration, float delay, Func<float, float> easingCurve, double currentTime) { }

		private void SwapFrameStates() { }

		public sealed override void Update(double currentTime) { }

		public sealed override void UpdateAnimation(VisualElement ve, StylePropertyId id) { }

		private void UpdateProgress(double currentTime) { }

	}

	private class ValuesBackgroundPosition
	{

		public ValuesBackgroundPosition() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateComputedStyle() { }

	}

	private class ValuesBackgroundRepeat
	{

		public ValuesBackgroundRepeat() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateComputedStyle() { }

	}

	private class ValuesBackgroundSize
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<TransformOrigin, TransformOrigin, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<BackgroundSize, BackgroundSize, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<BackgroundSize, BackgroundSize, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesBackgroundSize() { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref BackgroundSize a, ref BackgroundSize b) { }

		[CompilerGenerated]
		public override Func<BackgroundSize, BackgroundSize, bool> get_SameFunc() { }

		private static bool IsSame(BackgroundSize a, BackgroundSize b) { }

		private static BackgroundSize Lerp(BackgroundSize a, BackgroundSize b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesColor
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Length, Length, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Color, Color, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Color, Color, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesColor() { }

		[CompilerGenerated]
		public override Func<Color, Color, bool> get_SameFunc() { }

		private static bool IsSame(Color c, Color d) { }

		private static Color Lerp(Color a, Color b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private abstract class ValuesDiscrete`1
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Color, Color, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<T, T, bool> <SameFunc>k__BackingField; //Field offset: 0x0

		public override Func<T, T, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		protected ValuesDiscrete`1() { }

		[CompilerGenerated]
		public override Func<T, T, bool> get_SameFunc() { }

		private static bool IsSame(T a, T b) { }

		private static T Lerp(T a, T b, float t) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesEntityId
	{

		public ValuesEntityId() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateComputedStyle() { }

	}

	private class ValuesEnum
	{

		public ValuesEnum() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateComputedStyle() { }

	}

	private class ValuesFloat
	{
		public struct EmptyData
		{
			public static EmptyData<T> Default; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<float, float, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<float, float, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesFloat() { }

		[CompilerGenerated]
		public override Func<float, float, bool> get_SameFunc() { }

		private static bool IsSame(float a, float b) { }

		private static void Lerp(float a, float b, ref float result, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesInt
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<float, float, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<int, int, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<int, int, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesInt() { }

		[CompilerGenerated]
		public override Func<int, int, bool> get_SameFunc() { }

		private static bool IsSame(int a, int b) { }

		private static int Lerp(int a, int b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesLength
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<int, int, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Length, Length, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Length, Length, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesLength() { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref Length a, ref Length b) { }

		[CompilerGenerated]
		public override Func<Length, Length, bool> get_SameFunc() { }

		private static bool IsSame(Length a, Length b) { }

		internal static Length Lerp(Length a, Length b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesListFilterFunction
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<BackgroundSize, BackgroundSize, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<List<FilterFunction>, List<FilterFunction>, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<List<FilterFunction>, List<FilterFunction>, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesListFilterFunction() { }

		private static bool AreFilterDefinitionsCompatible(FilterFunctionDefinition filterDef1, FilterFunctionDefinition filterDef2) { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref List<FilterFunction> a, ref List<FilterFunction> b) { }

		protected override List<FilterFunction> Copy(List<FilterFunction> value) { }

		[CompilerGenerated]
		public override Func<List<FilterFunction>, List<FilterFunction>, bool> get_SameFunc() { }

		private static FilterFunction GetFunctionOrDefault(ref List<FilterFunction> srcList, ref List<FilterFunction> refList, int index) { }

		private static bool IsSame(List<FilterFunction> a, List<FilterFunction> b) { }

		private static void Lerp(List<FilterFunction> a, List<FilterFunction> b, ref List<FilterFunction> result, float t) { }

		private static FilterParameter LerpFilterParameters(FilterParameter a, FilterParameter b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesRatio
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Rotate, Rotate, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Ratio, Ratio, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Ratio, Ratio, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesRatio() { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref Ratio a, ref Ratio b) { }

		[CompilerGenerated]
		public override Func<Ratio, Ratio, bool> get_SameFunc() { }

		private static bool IsSame(Ratio a, Ratio b) { }

		private static Ratio Lerp(Ratio a, Ratio b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesRotate
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Scale, Scale, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Rotate, Rotate, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Rotate, Rotate, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesRotate() { }

		[CompilerGenerated]
		public override Func<Rotate, Rotate, bool> get_SameFunc() { }

		private static bool IsSame(Rotate a, Rotate b) { }

		private static Rotate Lerp(Rotate a, Rotate b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesScale
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<TextShadow, TextShadow, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Scale, Scale, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Scale, Scale, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesScale() { }

		[CompilerGenerated]
		public override Func<Scale, Scale, bool> get_SameFunc() { }

		private static bool IsSame(Scale a, Scale b) { }

		private static Scale Lerp(Scale a, Scale b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesTextShadow
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<T, T, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<TextShadow, TextShadow, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<TextShadow, TextShadow, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesTextShadow() { }

		[CompilerGenerated]
		public override Func<TextShadow, TextShadow, bool> get_SameFunc() { }

		private static bool IsSame(TextShadow a, TextShadow b) { }

		private static TextShadow Lerp(TextShadow a, TextShadow b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesTransformOrigin
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Translate, Translate, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<TransformOrigin, TransformOrigin, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<TransformOrigin, TransformOrigin, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesTransformOrigin() { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref TransformOrigin a, ref TransformOrigin b) { }

		[CompilerGenerated]
		public override Func<TransformOrigin, TransformOrigin, bool> get_SameFunc() { }

		private static bool IsSame(TransformOrigin a, TransformOrigin b) { }

		private static TransformOrigin Lerp(TransformOrigin a, TransformOrigin b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private class ValuesTranslate
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Func<Ratio, Ratio, bool> <0>__IsSame; //Field offset: 0x0

		}

		[CompilerGenerated]
		private readonly Func<Translate, Translate, bool> <SameFunc>k__BackingField; //Field offset: 0x88

		public override Func<Translate, Translate, bool> SameFunc
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ValuesTranslate() { }

		protected sealed override bool ConvertUnits(VisualElement owner, StylePropertyId prop, ref Translate a, ref Translate b) { }

		[CompilerGenerated]
		public override Func<Translate, Translate, bool> get_SameFunc() { }

		private static bool IsSame(Translate a, Translate b) { }

		private static Translate Lerp(Translate a, Translate b, float t) { }

		protected sealed override void UpdateComputedStyle() { }

		protected sealed override void UpdateComputedStyle(int i) { }

		protected sealed override void UpdateValues() { }

	}

	private double m_CurrentTime; //Field offset: 0x10
	private ValuesFloat m_Floats; //Field offset: 0x18
	private ValuesInt m_Ints; //Field offset: 0x20
	private ValuesLength m_Lengths; //Field offset: 0x28
	private ValuesColor m_Colors; //Field offset: 0x30
	private ValuesEnum m_Enums; //Field offset: 0x38
	private ValuesEntityId m_EntityIds; //Field offset: 0x40
	private ValuesTextShadow m_TextShadows; //Field offset: 0x48
	private ValuesScale m_Scale; //Field offset: 0x50
	private ValuesRotate m_Rotate; //Field offset: 0x58
	private ValuesRatio m_Ratio; //Field offset: 0x60
	private ValuesTranslate m_Translate; //Field offset: 0x68
	private ValuesTransformOrigin m_TransformOrigin; //Field offset: 0x70
	private ValuesBackgroundPosition m_BackgroundPosition; //Field offset: 0x78
	private ValuesBackgroundRepeat m_BackgroundRepeat; //Field offset: 0x80
	private ValuesBackgroundSize m_BackgroundSize; //Field offset: 0x88
	private ValuesListFilterFunction m_FilterFunctions; //Field offset: 0x90
	private ValuesMaterialDefinition m_MaterialDefinition; //Field offset: 0x98
	private readonly List<Values> m_AllValues; //Field offset: 0xA0
	private readonly Dictionary<StylePropertyId, Values> m_PropertyToValues; //Field offset: 0xA8

	public StylePropertyAnimationSystem(BaseVisualElementPanel p) { }

	public void CancelAllAnimations(VisualElement owner) { }

	public void CancelAllAnimations() { }

	public void CancelAnimation(VisualElement owner, StylePropertyId id) { }

	private double CurrentTimeSeconds() { }

	public void GetAllAnimations(VisualElement owner, List<StylePropertyId> propertyIds) { }

	private T GetOrCreate(ref T values) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, MaterialDefinition startValue, MaterialDefinition endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, List<FilterFunction> startValue, List<FilterFunction> endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundSize startValue, BackgroundSize endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundRepeat startValue, BackgroundRepeat endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, BackgroundPosition startValue, BackgroundPosition endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, TransformOrigin startValue, TransformOrigin endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Ratio startValue, Ratio endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Rotate startValue, Rotate endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Scale startValue, Scale endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, TextShadow startValue, TextShadow endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, EntityId startValue, EntityId endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Color startValue, Color endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Length startValue, Length endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, int startValue, int endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, float startValue, float endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	private bool StartTransition(VisualElement owner, StylePropertyId prop, T startValue, T endValue, int durationMs, int delayMs, Func<float, float> easingCurve, Values<T> values) { }

	public bool StartTransition(VisualElement owner, StylePropertyId prop, Translate startValue, Translate endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public bool StartTransitionEnum(VisualElement owner, StylePropertyId prop, int startValue, int endValue, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public void Update(double updateTime) { }

	public void UpdateAnimation(VisualElement owner, StylePropertyId id) { }

	private void UpdateTracking(Values<T> values) { }

}

