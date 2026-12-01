namespace UnityEngine.Rendering.Universal;

public class DebugDisplaySettingsLighting : KeyValuePair<Edge, List<Edge>>, T, KeyValuePair<int, Vector3>
{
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
		private sealed class <>c__DisplayClass0_0
		{
			public DebugDisplaySettingsLighting data; //Field offset: 0x10

			public <>c__DisplayClass0_0() { }

			internal int <CreateLightingDebugMode>b__0() { }

			internal void <CreateLightingDebugMode>b__1(int value) { }

			internal int <CreateLightingDebugMode>b__2() { }

			internal void <CreateLightingDebugMode>b__3(int value) { }

		}

		private sealed class <>c__DisplayClass1_0
		{
			public DebugDisplaySettingsLighting data; //Field offset: 0x10

			public <>c__DisplayClass1_0() { }

			internal Enum <CreateLightingFeatures>b__0() { }

			internal void <CreateLightingFeatures>b__1(Enum value) { }

		}

		private class SettingsPanel : DebugDisplaySettingsPanel
		{
			public sealed class TextureResources
			{
				public Texture2D blueNoise64LTex; //Field offset: 0x10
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

	private DebugLightingMode <lightingDebugMode>k__BackingField; //Field offset: 0x10
	private DebugLightingFeatureFlags <lightingFeatureFlags>k__BackingField; //Field offset: 0x14
	private HDRDebugMode <hdrDebugMode>k__BackingField; //Field offset: 0x18

	public bool AreAnySettingsActive
	{
		 get { } //Length: 40
	}

	public HDRDebugMode hdrDebugMode
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DebugLightingFeatureFlags lightingFeatureFlags
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DebugDisplaySettingsLighting() { }

	public bool get_AreAnySettingsActive() { }

	public HDRDebugMode get_hdrDebugMode() { }

	public bool get_IsLightingActive() { }

	public bool get_IsPostProcessingAllowed() { }

	public DebugLightingMode get_lightingDebugMode() { }

	public DebugLightingFeatureFlags get_lightingFeatureFlags() { }

	public void set_hdrDebugMode(HDRDebugMode value) { }

	public void set_lightingDebugMode(DebugLightingMode value) { }

	public void set_lightingFeatureFlags(DebugLightingFeatureFlags value) { }

	private IDebugDisplaySettingsPanelDisposable UnityEngine.Rendering.IDebugDisplaySettingsData.CreatePanel() { }

}

