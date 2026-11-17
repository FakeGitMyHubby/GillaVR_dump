namespace UnityEngine.Android;

[NativeAsStruct]
[NativeHeader("Modules/AndroidJNI/Public/AndroidConfiguration.bindings.h")]
[RequiredByNativeCode]
public sealed class AndroidConfiguration
{
	[CompilerGenerated]
	private int <colorMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <densityDpi>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private float <fontScale>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <fontWeightAdjustment>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private AndroidKeyboard <keyboard>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private AndroidHardwareKeyboardHidden <hardKeyboardHidden>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private AndroidKeyboardHidden <keyboardHidden>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <mobileCountryCode>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <mobileNetworkCode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private AndroidNavigation <navigation>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private AndroidNavigationHidden <navigationHidden>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private AndroidOrientation <orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <screenHeightDp>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <screenWidthDp>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private int <smallestScreenWidthDp>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <screenLayout>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private AndroidTouchScreen <touchScreen>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <uiMode>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private string <primaryLocaleCountry>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <primaryLocaleLanguage>k__BackingField; //Field offset: 0x60

	private int colorMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidColorModeHdr colorModeHdr
	{
		 get { } //Length: 12
	}

	public AndroidColorModeWideColorGamut colorModeWideColorGamut
	{
		 get { } //Length: 12
	}

	public int densityDpi
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float fontScale
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int fontWeightAdjustment
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidHardwareKeyboardHidden hardKeyboardHidden
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidKeyboard keyboard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidKeyboardHidden keyboardHidden
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidLocale[] locales
	{
		 get { } //Length: 312
	}

	public int mobileCountryCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int mobileNetworkCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidNavigation navigation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidNavigationHidden navigationHidden
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidOrientation orientation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private string primaryLocaleCountry
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private string primaryLocaleLanguage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int screenHeightDp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private int screenLayout
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidScreenLayoutDirection screenLayoutDirection
	{
		 get { } //Length: 12
	}

	public AndroidScreenLayoutLong screenLayoutLong
	{
		 get { } //Length: 12
	}

	public AndroidScreenLayoutRound screenLayoutRound
	{
		 get { } //Length: 12
	}

	public AndroidScreenLayoutSize screenLayoutSize
	{
		 get { } //Length: 12
	}

	public int screenWidthDp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int smallestScreenWidthDp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidTouchScreen touchScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private int uiMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AndroidUIModeNight uiModeNight
	{
		 get { } //Length: 12
	}

	public AndroidUIModeType uiModeType
	{
		 get { } //Length: 12
	}

	[CompilerGenerated]
	private int get_colorMode() { }

	public AndroidColorModeHdr get_colorModeHdr() { }

	public AndroidColorModeWideColorGamut get_colorModeWideColorGamut() { }

	[CompilerGenerated]
	public int get_densityDpi() { }

	[CompilerGenerated]
	public float get_fontScale() { }

	[CompilerGenerated]
	public int get_fontWeightAdjustment() { }

	[CompilerGenerated]
	public AndroidHardwareKeyboardHidden get_hardKeyboardHidden() { }

	[CompilerGenerated]
	public AndroidKeyboard get_keyboard() { }

	[CompilerGenerated]
	public AndroidKeyboardHidden get_keyboardHidden() { }

	public AndroidLocale[] get_locales() { }

	[CompilerGenerated]
	public int get_mobileCountryCode() { }

	[CompilerGenerated]
	public int get_mobileNetworkCode() { }

	[CompilerGenerated]
	public AndroidNavigation get_navigation() { }

	[CompilerGenerated]
	public AndroidNavigationHidden get_navigationHidden() { }

	[CompilerGenerated]
	public AndroidOrientation get_orientation() { }

	[CompilerGenerated]
	private string get_primaryLocaleCountry() { }

	[CompilerGenerated]
	private string get_primaryLocaleLanguage() { }

	[CompilerGenerated]
	public int get_screenHeightDp() { }

	[CompilerGenerated]
	private int get_screenLayout() { }

	public AndroidScreenLayoutDirection get_screenLayoutDirection() { }

	public AndroidScreenLayoutLong get_screenLayoutLong() { }

	public AndroidScreenLayoutRound get_screenLayoutRound() { }

	public AndroidScreenLayoutSize get_screenLayoutSize() { }

	[CompilerGenerated]
	public int get_screenWidthDp() { }

	[CompilerGenerated]
	public int get_smallestScreenWidthDp() { }

	[CompilerGenerated]
	public AndroidTouchScreen get_touchScreen() { }

	[CompilerGenerated]
	private int get_uiMode() { }

	public AndroidUIModeNight get_uiModeNight() { }

	public AndroidUIModeType get_uiModeType() { }

	public override string ToString() { }

}

