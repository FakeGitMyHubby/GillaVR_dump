namespace UnityEngine.Rendering.Universal;

public class DebugDisplaySettingsRendering : T, AlignOfHelper<DrawInstance>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public DebugDisplaySettingsRendering data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <.ctor>b__0() { }

	}

	private static class Strings
	{
		public const string RangeValidationSettingsContainerName = null; //Field offset: 0x0
		public static readonly NameAndTooltip MapOverlays; //Field offset: 0x0
		public static readonly NameAndTooltip ReflectionProbeAtlasDebugWarning; //Field offset: 0x10
		public static readonly NameAndTooltip StpDebugWarning; //Field offset: 0x20
		public static readonly NameAndTooltip StpDebugViews; //Field offset: 0x30
		public static readonly NameAndTooltip MapSize; //Field offset: 0x40
		public static readonly NameAndTooltip AdditionalWireframeModes; //Field offset: 0x50
		public static readonly NameAndTooltip WireframeNotSupportedWarning; //Field offset: 0x60
		public static readonly NameAndTooltip OverdrawMode; //Field offset: 0x70
		public static readonly NameAndTooltip MaxOverdrawCount; //Field offset: 0x80
		public static readonly NameAndTooltip MipMapDisableMipCaching; //Field offset: 0x90
		public static readonly NameAndTooltip MipMapDebugView; //Field offset: 0xA0
		public static readonly NameAndTooltip MipMapDebugOpacity; //Field offset: 0xB0
		public static readonly NameAndTooltip MipMapMaterialTextureSlot; //Field offset: 0xC0
		public static readonly NameAndTooltip MipMapTerrainTexture; //Field offset: 0xD0
		public static readonly NameAndTooltip MipMapDisplayStatusCodes; //Field offset: 0xE0
		public static readonly NameAndTooltip MipMapActivityTimespan; //Field offset: 0xF0
		public static readonly NameAndTooltip MipMapCombinePerMaterial; //Field offset: 0x100
		public static readonly NameAndTooltip PostProcessing; //Field offset: 0x110
		public static readonly NameAndTooltip MSAA; //Field offset: 0x120
		public static readonly NameAndTooltip HDR; //Field offset: 0x130
		public static readonly NameAndTooltip TaaDebugMode; //Field offset: 0x140
		public static readonly NameAndTooltip PixelValidationMode; //Field offset: 0x150
		public static readonly NameAndTooltip Channels; //Field offset: 0x160
		public static readonly NameAndTooltip ValueRangeMin; //Field offset: 0x170
		public static readonly NameAndTooltip ValueRangeMax; //Field offset: 0x180

		private static Strings() { }

	}

	public enum TaaDebugMode : int
	{
		None = null,
		ShowRawFrame = null,
		ShowRawFrameNoJitter = null,
		ShowClampedHistory = null,
	}

	internal static class WidgetFactory
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<int> <>9__2_4; //Field offset: 0x8
			public static Func<int> <>9__2_5; //Field offset: 0x10
			public static Func<int> <>9__6_3; //Field offset: 0x18
			public static Func<int> <>9__6_4; //Field offset: 0x20
			public static Func<bool> <>9__7_0; //Field offset: 0x28
			public static Action<bool> <>9__7_1; //Field offset: 0x30
			public static Func<float> <>9__9_4; //Field offset: 0x38
			public static Func<float> <>9__9_5; //Field offset: 0x40
			public static Func<bool> <>9__9_10; //Field offset: 0x48
			public static Func<float> <>9__11_3; //Field offset: 0x50
			public static Func<float> <>9__11_4; //Field offset: 0x58

			private static <>c() { }

			public <>c() { }

			internal int <CreateMapOverlaySize>b__2_4() { }

			internal int <CreateMapOverlaySize>b__2_5() { }

			internal int <CreateMaxOverdrawCount>b__6_3() { }

			internal int <CreateMaxOverdrawCount>b__6_4() { }

			internal float <CreateMipMapDebugCooldownSlider>b__11_3() { }

			internal float <CreateMipMapDebugCooldownSlider>b__11_4() { }

			internal bool <CreateMipMapDebugSettings>b__9_10() { }

			internal float <CreateMipMapDebugSettings>b__9_4() { }

			internal float <CreateMipMapDebugSettings>b__9_5() { }

			internal bool <CreateMipMapDebugWidget>b__7_0() { }

			internal void <CreateMipMapDebugWidget>b__7_1(bool value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass0_0() { }

			internal int <CreateMapOverlays>b__0() { }

			internal void <CreateMapOverlays>b__1(int value) { }

			internal int <CreateMapOverlays>b__2() { }

			internal void <CreateMapOverlays>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass1_0() { }

			internal bool <CreateStpDebugViews>b__0() { }

			internal bool <CreateStpDebugViews>b__1() { }

			internal int <CreateStpDebugViews>b__2() { }

			internal void <CreateStpDebugViews>b__3(int value) { }

			internal int <CreateStpDebugViews>b__4() { }

			internal void <CreateStpDebugViews>b__5(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass10_0() { }

			internal int <CreateMipMapDebugSlotSelector>b__0() { }

			internal void <CreateMipMapDebugSlotSelector>b__1(int value) { }

			internal int <CreateMipMapDebugSlotSelector>b__2() { }

			internal void <CreateMipMapDebugSlotSelector>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass11_0() { }

			internal bool <CreateMipMapDebugCooldownSlider>b__0() { }

			internal float <CreateMipMapDebugCooldownSlider>b__1() { }

			internal void <CreateMipMapDebugCooldownSlider>b__2(float value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass12_0() { }

			internal bool <CreateMipMapShowStatusCodeToggle>b__0() { }

			internal bool <CreateMipMapShowStatusCodeToggle>b__1() { }

			internal void <CreateMipMapShowStatusCodeToggle>b__2(bool value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass13_0() { }

			internal int <CreatePostProcessing>b__0() { }

			internal void <CreatePostProcessing>b__1(int value) { }

			internal int <CreatePostProcessing>b__2() { }

			internal void <CreatePostProcessing>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass14_0() { }

			internal bool <CreateMSAA>b__0() { }

			internal void <CreateMSAA>b__1(bool value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass15_0() { }

			internal bool <CreateHDR>b__0() { }

			internal void <CreateHDR>b__1(bool value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass16_0() { }

			internal int <CreateTaaDebugMode>b__0() { }

			internal void <CreateTaaDebugMode>b__1(int value) { }

			internal int <CreateTaaDebugMode>b__2() { }

			internal void <CreateTaaDebugMode>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass17_0() { }

			internal int <CreatePixelValidationMode>b__0() { }

			internal void <CreatePixelValidationMode>b__1(int value) { }

			internal int <CreatePixelValidationMode>b__2() { }

			internal void <CreatePixelValidationMode>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass18_0() { }

			internal int <CreatePixelValidationChannels>b__0() { }

			internal void <CreatePixelValidationChannels>b__1(int value) { }

			internal int <CreatePixelValidationChannels>b__2() { }

			internal void <CreatePixelValidationChannels>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass19_0() { }

			internal float <CreatePixelValueRangeMin>b__0() { }

			internal void <CreatePixelValueRangeMin>b__1(float value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass2_0() { }

			internal bool <CreateMapOverlaySize>b__0() { }

			internal bool <CreateMapOverlaySize>b__1() { }

			internal int <CreateMapOverlaySize>b__2() { }

			internal void <CreateMapOverlaySize>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass20_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass20_0() { }

			internal float <CreatePixelValueRangeMax>b__0() { }

			internal void <CreatePixelValueRangeMax>b__1(float value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass3_0() { }

			internal int <CreateAdditionalWireframeShaderViews>b__0() { }

			internal void <CreateAdditionalWireframeShaderViews>b__1(int value) { }

			internal int <CreateAdditionalWireframeShaderViews>b__2() { }

			internal void <CreateAdditionalWireframeShaderViews>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass4_0() { }

			internal bool <CreateWireframeNotSupportedWarning>b__0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass5_0() { }

			internal int <CreateOverdrawMode>b__0() { }

			internal void <CreateOverdrawMode>b__1(int value) { }

			internal int <CreateOverdrawMode>b__2() { }

			internal void <CreateOverdrawMode>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass6_0() { }

			internal bool <CreateMaxOverdrawCount>b__0() { }

			internal int <CreateMaxOverdrawCount>b__1() { }

			internal void <CreateMaxOverdrawCount>b__2(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public DebugDisplaySettingsRendering data; //Field offset: 0x10

			public <>c__DisplayClass8_0() { }

			internal int <CreateMipMapMode>b__0() { }

			internal void <CreateMipMapMode>b__1(int value) { }

			internal int <CreateMipMapMode>b__2() { }

			internal void <CreateMipMapMode>b__3(int value) { }

		}

		[DisplayInfo(name = "Material", order = 2)]
		internal class SettingsPanel
		{
			[CompilerGenerated]
			private sealed class <>c__DisplayClass9_0
			{
				public DebugDisplaySettingsMaterial data; //Field offset: 0x10

				public <>c__DisplayClass9_0() { }

				internal float <CreateAlbedoMaxLuminance>b__0() { }

				internal void <CreateAlbedoMaxLuminance>b__1(float value) { }

			}


			public SettingsPanel(DebugDisplaySettingsMaterial data) { }

		}


		internal static Widget CreateAdditionalWireframeShaderViews(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateHDR(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMapOverlays(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMapOverlaySize(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMaxOverdrawCount(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMipMapDebugCooldownSlider(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMipMapDebugSettings(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMipMapDebugSlotSelector(DebugDisplaySettingsRendering data, Func<bool> hiddenCB, GUIContent[] texSlotStrings, int[] texSlotValues) { }

		internal static Widget CreateMipMapDebugWidget(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMipMapMode(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMipMapShowStatusCodeToggle(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateMSAA(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateOverdrawMode(DebugDisplaySettingsRendering data) { }

		internal static Widget CreatePixelValidationChannels(DebugDisplaySettingsRendering data) { }

		internal static Widget CreatePixelValidationMode(DebugDisplaySettingsRendering data) { }

		internal static Widget CreatePixelValueRangeMax(DebugDisplaySettingsRendering data) { }

		internal static Widget CreatePixelValueRangeMin(DebugDisplaySettingsRendering data) { }

		internal static Widget CreatePostProcessing(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateStpDebugViews(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateTaaDebugMode(DebugDisplaySettingsRendering data) { }

		internal static Widget CreateWireframeNotSupportedWarning(DebugDisplaySettingsRendering data) { }

	}

	private DebugWireframeMode m_WireframeMode; //Field offset: 0x10
	private bool m_Overdraw; //Field offset: 0x14
	private DebugOverdrawMode m_OverdrawMode; //Field offset: 0x18
	[CompilerGenerated]
	private int <maxOverdrawCount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private DebugFullScreenMode <fullScreenDebugMode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <stpDebugViewIndex>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <fullScreenDebugModeOutputSizeScreenPercent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DebugSceneOverrideMode <sceneOverrideMode>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private DebugMipInfoMode <mipInfoMode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <mipDebugStatusShowCode>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private DebugMipMapStatusMode <mipDebugStatusMode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <mipDebugOpacity>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private float <mipDebugRecentUpdateCooldown>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <mipDebugMaterialTextureSlot>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private bool <showInfoForAllSlots>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private DebugMipMapModeTerrainTexture <mipDebugTerrainTexture>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private DebugPostProcessingMode <postProcessingDebugMode>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <enableMsaa>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <enableHDR>k__BackingField; //Field offset: 0x55
	[CompilerGenerated]
	private TaaDebugMode <taaDebugMode>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private DebugValidationMode <validationMode>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private PixelValidationChannels <validationChannels>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <validationRangeMin>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private float <validationRangeMax>k__BackingField; //Field offset: 0x68

	public bool AreAnySettingsActive
	{
		 get { } //Length: 84
	}

	internal bool blockReflectionProbeAtlasOverlay
	{
		 get { } //Length: 220
	}

	internal bool blockSTPOverlay
	{
		 get { } //Length: 192
	}

	internal bool canAggregateData
	{
		 get { } //Length: 20
	}

	public bool enableHDR
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool enableMsaa
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugFullScreenMode fullScreenDebugMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int fullScreenDebugModeOutputSizeScreenPercent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsLightingActive
	{
		 get { } //Length: 32
	}

	public bool IsPostProcessingAllowed
	{
		 get { } //Length: 40
	}

	public int maxOverdrawCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int mipDebugMaterialTextureSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float mipDebugOpacity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float mipDebugRecentUpdateCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugMipMapStatusMode mipDebugStatusMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool mipDebugStatusShowCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugMipMapModeTerrainTexture mipDebugTerrainTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugMipInfoMode mipInfoMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("overdraw has been deprecated. Use overdrawMode instead. #from(2022.2) #breakingFrom(2023.1)", True)]
	public bool overdraw
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public DebugOverdrawMode overdrawMode
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public DebugPostProcessingMode postProcessingDebugMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal DebugSceneOverrideMode sceneOverrideMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool showInfoForAllSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal int stpDebugViewIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TaaDebugMode taaDebugMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PixelValidationChannels validationChannels
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugValidationMode validationMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float validationRangeMax
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float validationRangeMin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugWireframeMode wireframeMode
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public DebugDisplaySettingsRendering() { }

	public bool get_AreAnySettingsActive() { }

	internal bool get_blockReflectionProbeAtlasOverlay() { }

	internal bool get_blockSTPOverlay() { }

	internal bool get_canAggregateData() { }

	[CompilerGenerated]
	public bool get_enableHDR() { }

	[CompilerGenerated]
	public bool get_enableMsaa() { }

	[CompilerGenerated]
	public DebugFullScreenMode get_fullScreenDebugMode() { }

	[CompilerGenerated]
	public int get_fullScreenDebugModeOutputSizeScreenPercent() { }

	public bool get_IsLightingActive() { }

	public bool get_IsPostProcessingAllowed() { }

	[CompilerGenerated]
	public int get_maxOverdrawCount() { }

	[CompilerGenerated]
	public int get_mipDebugMaterialTextureSlot() { }

	[CompilerGenerated]
	public float get_mipDebugOpacity() { }

	[CompilerGenerated]
	public float get_mipDebugRecentUpdateCooldown() { }

	[CompilerGenerated]
	public DebugMipMapStatusMode get_mipDebugStatusMode() { }

	[CompilerGenerated]
	public bool get_mipDebugStatusShowCode() { }

	[CompilerGenerated]
	public DebugMipMapModeTerrainTexture get_mipDebugTerrainTexture() { }

	[CompilerGenerated]
	public DebugMipInfoMode get_mipInfoMode() { }

	public bool get_overdraw() { }

	public DebugOverdrawMode get_overdrawMode() { }

	[CompilerGenerated]
	public DebugPostProcessingMode get_postProcessingDebugMode() { }

	[CompilerGenerated]
	internal DebugSceneOverrideMode get_sceneOverrideMode() { }

	[CompilerGenerated]
	public bool get_showInfoForAllSlots() { }

	[CompilerGenerated]
	internal int get_stpDebugViewIndex() { }

	[CompilerGenerated]
	public TaaDebugMode get_taaDebugMode() { }

	[CompilerGenerated]
	public PixelValidationChannels get_validationChannels() { }

	[CompilerGenerated]
	public DebugValidationMode get_validationMode() { }

	[CompilerGenerated]
	public float get_validationRangeMax() { }

	[CompilerGenerated]
	public float get_validationRangeMin() { }

	public DebugWireframeMode get_wireframeMode() { }

	[CompilerGenerated]
	public void set_enableHDR(bool value) { }

	[CompilerGenerated]
	public void set_enableMsaa(bool value) { }

	[CompilerGenerated]
	public void set_fullScreenDebugMode(DebugFullScreenMode value) { }

	[CompilerGenerated]
	public void set_fullScreenDebugModeOutputSizeScreenPercent(int value) { }

	[CompilerGenerated]
	public void set_maxOverdrawCount(int value) { }

	[CompilerGenerated]
	public void set_mipDebugMaterialTextureSlot(int value) { }

	[CompilerGenerated]
	public void set_mipDebugOpacity(float value) { }

	[CompilerGenerated]
	public void set_mipDebugRecentUpdateCooldown(float value) { }

	[CompilerGenerated]
	public void set_mipDebugStatusMode(DebugMipMapStatusMode value) { }

	[CompilerGenerated]
	public void set_mipDebugStatusShowCode(bool value) { }

	[CompilerGenerated]
	public void set_mipDebugTerrainTexture(DebugMipMapModeTerrainTexture value) { }

	[CompilerGenerated]
	public void set_mipInfoMode(DebugMipInfoMode value) { }

	public void set_overdraw(bool value) { }

	public void set_overdrawMode(DebugOverdrawMode value) { }

	[CompilerGenerated]
	public void set_postProcessingDebugMode(DebugPostProcessingMode value) { }

	[CompilerGenerated]
	internal void set_sceneOverrideMode(DebugSceneOverrideMode value) { }

	[CompilerGenerated]
	public void set_showInfoForAllSlots(bool value) { }

	[CompilerGenerated]
	internal void set_stpDebugViewIndex(int value) { }

	[CompilerGenerated]
	public void set_taaDebugMode(TaaDebugMode value) { }

	[CompilerGenerated]
	public void set_validationChannels(PixelValidationChannels value) { }

	[CompilerGenerated]
	public void set_validationMode(DebugValidationMode value) { }

	[CompilerGenerated]
	public void set_validationRangeMax(float value) { }

	[CompilerGenerated]
	public void set_validationRangeMin(float value) { }

	public void set_wireframeMode(DebugWireframeMode value) { }

	public bool TryGetScreenClearColor(ref Color color) { }

	private IDebugDisplaySettingsPanelDisposable UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel() { }

	private void UpdateDebugSceneOverrideMode() { }

}

