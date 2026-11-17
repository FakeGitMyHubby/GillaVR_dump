namespace UnityEngine.Rendering.Universal;

public class DebugDisplaySettingsLighting : T, AlignOfHelper<CullingSplit>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public DebugDisplaySettingsLighting data; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal int <CreateHDRDebugMode>b__0() { }

		internal void <CreateHDRDebugMode>b__1(int value) { }

		internal int <CreateHDRDebugMode>b__2() { }

		internal void <CreateHDRDebugMode>b__3(int value) { }

	}

	internal static class Strings
	{
		public static readonly NameAndTooltip LightingDebugMode; //Field offset: 0x0
		public static readonly NameAndTooltip LightingFeatures; //Field offset: 0x10
		public static readonly NameAndTooltip HDRDebugMode; //Field offset: 0x20

		private static Strings() { }

	}

	internal static class WidgetFactory
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public DebugDisplaySettingsLighting data; //Field offset: 0x10

			public <>c__DisplayClass0_0() { }

			internal int <CreateLightingDebugMode>b__0() { }

			internal void <CreateLightingDebugMode>b__1(int value) { }

			internal int <CreateLightingDebugMode>b__2() { }

			internal void <CreateLightingDebugMode>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public DebugDisplaySettingsLighting data; //Field offset: 0x10

			public <>c__DisplayClass1_0() { }

			internal Enum <CreateLightingFeatures>b__0() { }

			internal void <CreateLightingFeatures>b__1(Enum value) { }

		}

		[DisplayInfo(name = "Frequently Used", order = -1)]
		private class SettingsPanel : DebugDisplaySettingsPanel
		{
			[Obsolete("Moved to UniversalRenderPipelineRuntimeTextures on GraphicsSettings. #from(2023.3)")]
			[ReloadGroup]
			public sealed class TextureResources
			{
				[Reload("Textures/BlueNoise64/L/LDR_LLL1_0.png", 1)]
				public Texture2D blueNoise64LTex; //Field offset: 0x10
				[Reload("Textures/BayerMatrix.png", 1)]
				public Texture2D bayerMatrixTex; //Field offset: 0x18

				public TextureResources() { }

				public bool NeedsReload() { }

			}


			public SettingsPanel() { }

			private ContextMenuItem AddGoToSectionContextMenuItem(string panelName) { }

		}


		internal static Widget CreateHDRDebugMode(DebugDisplaySettingsLighting data) { }

		internal static Widget CreateLightingDebugMode(DebugDisplaySettingsLighting data) { }

		internal static Widget CreateLightingFeatures(DebugDisplaySettingsLighting data) { }

	}

	[CompilerGenerated]
	private DebugLightingMode <lightingDebugMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DebugLightingFeatureFlags <lightingFeatureFlags>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private HDRDebugMode <hdrDebugMode>k__BackingField; //Field offset: 0x18

	public bool AreAnySettingsActive
	{
		 get { } //Length: 40
	}

	public HDRDebugMode hdrDebugMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsLightingActive
	{
		 get { } //Length: 8
	}

	public bool IsPostProcessingAllowed
	{
		 get { } //Length: 20
	}

	public DebugLightingMode lightingDebugMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugLightingFeatureFlags lightingFeatureFlags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DebugDisplaySettingsLighting() { }

	public bool get_AreAnySettingsActive() { }

	[CompilerGenerated]
	public HDRDebugMode get_hdrDebugMode() { }

	public bool get_IsLightingActive() { }

	public bool get_IsPostProcessingAllowed() { }

	[CompilerGenerated]
	public DebugLightingMode get_lightingDebugMode() { }

	[CompilerGenerated]
	public DebugLightingFeatureFlags get_lightingFeatureFlags() { }

	[CompilerGenerated]
	public void set_hdrDebugMode(HDRDebugMode value) { }

	[CompilerGenerated]
	public void set_lightingDebugMode(DebugLightingMode value) { }

	[CompilerGenerated]
	public void set_lightingFeatureFlags(DebugLightingFeatureFlags value) { }

	private IDebugDisplaySettingsPanelDisposable UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel() { }

}

