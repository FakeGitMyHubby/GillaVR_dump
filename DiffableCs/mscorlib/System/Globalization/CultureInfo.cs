namespace System.Globalization;

[ComVisible(True)]
public class CultureInfo : T, TKey
{
	private struct Data
	{
		public int ansi; //Field offset: 0x0
		public int ebcdic; //Field offset: 0x4
		public int mac; //Field offset: 0x8
		public int oem; //Field offset: 0xC
		public bool right_to_left; //Field offset: 0x10
		public byte list_sep; //Field offset: 0x11

	}

	internal struct NumberFormatEntryManaged
	{
		internal int currency_decimal_digits; //Field offset: 0x0
		internal int currency_decimal_separator; //Field offset: 0x4
		internal int currency_group_separator; //Field offset: 0x8
		internal int currency_group_sizes0; //Field offset: 0xC
		internal int currency_group_sizes1; //Field offset: 0x10
		internal int currency_negative_pattern; //Field offset: 0x14
		internal int currency_positive_pattern; //Field offset: 0x18
		internal int currency_symbol; //Field offset: 0x1C
		internal int nan_symbol; //Field offset: 0x20
		internal int negative_infinity_symbol; //Field offset: 0x24
		internal int negative_sign; //Field offset: 0x28
		internal int number_decimal_digits; //Field offset: 0x2C
		internal int number_decimal_separator; //Field offset: 0x30
		internal int number_group_separator; //Field offset: 0x34
		internal int number_group_sizes0; //Field offset: 0x38
		internal int number_group_sizes1; //Field offset: 0x3C
		internal int number_negative_pattern; //Field offset: 0x40
		internal int per_mille_symbol; //Field offset: 0x44
		internal int percent_negative_pattern; //Field offset: 0x48
		internal int percent_positive_pattern; //Field offset: 0x4C
		internal int percent_symbol; //Field offset: 0x50
		internal int positive_infinity_symbol; //Field offset: 0x54
		internal int positive_sign; //Field offset: 0x58

	}

	private static CultureInfo invariant_culture_info; //Field offset: 0x0
	private const string MSG_READONLY = null; //Field offset: 0x0
	internal const int LOCALE_INVARIANT = null; //Field offset: 0x0
	private const int CalendarTypeBits = null; //Field offset: 0x0
	internal const int InvariantCultureId = null; //Field offset: 0x0
	private static object shared_table_lock; //Field offset: 0x8
	private static CultureInfo default_current_culture; //Field offset: 0x10
	private static CultureInfo s_DefaultThreadCurrentUICulture; //Field offset: 0x18
	private static CultureInfo s_DefaultThreadCurrentCulture; //Field offset: 0x20
	private static Dictionary<int, CultureInfo> shared_by_number; //Field offset: 0x28
	private static Dictionary<string, CultureInfo> shared_by_name; //Field offset: 0x30
	private static CultureInfo s_UserPreferredCultureInfoInAppX; //Field offset: 0x38
	internal static readonly bool IsTaiwanSku; //Field offset: 0x40
	private bool m_isReadOnly; //Field offset: 0x10
	private int cultureID; //Field offset: 0x14
	private int parent_lcid; //Field offset: 0x18
	private int datetime_index; //Field offset: 0x1C
	private int number_index; //Field offset: 0x20
	private int default_calendar_type; //Field offset: 0x24
	private bool m_useUserOverride; //Field offset: 0x28
	internal NumberFormatInfo numInfo; //Field offset: 0x30
	internal DateTimeFormatInfo dateTimeInfo; //Field offset: 0x38
	private TextInfo textInfo; //Field offset: 0x40
	internal string m_name; //Field offset: 0x48
	private string englishname; //Field offset: 0x50
	private string nativename; //Field offset: 0x58
	private string iso3lang; //Field offset: 0x60
	private string iso2lang; //Field offset: 0x68
	private string win3lang; //Field offset: 0x70
	private string territory; //Field offset: 0x78
	private string[] native_calendar_names; //Field offset: 0x80
	private CompareInfo compareInfo; //Field offset: 0x88
	private readonly void* textinfo_data; //Field offset: 0x90
	private int m_dataItem; //Field offset: 0x98
	private Calendar calendar; //Field offset: 0xA0
	private CultureInfo parent_culture; //Field offset: 0xA8
	private bool constructed; //Field offset: 0xB0
	internal byte[] cached_serialized_form; //Field offset: 0xB8
	internal CultureData m_cultureData; //Field offset: 0xC0
	internal bool m_isInherited; //Field offset: 0xC8

	internal CultureData _cultureData
	{
		 get { } //Length: 8
	}

	internal bool _isInherited
	{
		 get { } //Length: 8
	}

	internal string _name
	{
		 get { } //Length: 8
	}

	public virtual Calendar Calendar
	{
		 get { } //Length: 152
	}

	internal int CalendarType
	{
		 get { } //Length: 112
	}

	public virtual CompareInfo CompareInfo
	{
		 get { } //Length: 392
	}

	public static CultureInfo CurrentCulture
	{
		 get { } //Length: 32
	}

	public static CultureInfo CurrentUICulture
	{
		 get { } //Length: 32
	}

	public virtual DateTimeFormatInfo DateTimeFormat
	{
		 get { } //Length: 360
		 set { } //Length: 208
	}

	public static CultureInfo DefaultThreadCurrentCulture
	{
		 get { } //Length: 96
	}

	public static CultureInfo DefaultThreadCurrentUICulture
	{
		 get { } //Length: 96
	}

	public virtual string EnglishName
	{
		 get { } //Length: 48
	}

	internal bool HasInvariantCultureName
	{
		 get { } //Length: 140
	}

	public static CultureInfo InvariantCulture
	{
		 get { } //Length: 96
	}

	public virtual bool IsNeutralCulture
	{
		 get { } //Length: 72
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public virtual int LCID
	{
		 get { } //Length: 8
	}

	public virtual string Name
	{
		 get { } //Length: 8
	}

	public virtual NumberFormatInfo NumberFormat
	{
		 get { } //Length: 164
		 set { } //Length: 208
	}

	public virtual CultureInfo Parent
	{
		 get { } //Length: 628
	}

	internal string SortName
	{
		 get { } //Length: 8
	}

	internal string Territory
	{
		 get { } //Length: 8
	}

	public virtual TextInfo TextInfo
	{
		 get { } //Length: 344
	}

	internal static CultureInfo UserDefaultCulture
	{
		 get { } //Length: 76
	}

	internal static CultureInfo UserDefaultUICulture
	{
		 get { } //Length: 76
	}

	private static CultureInfo() { }

	private CultureInfo() { }

	private CultureInfo(string name, bool useUserOverride, bool read_only) { }

	public CultureInfo(string name, bool useUserOverride) { }

	public CultureInfo(string name) { }

	private CultureInfo(int culture, bool useUserOverride, bool read_only) { }

	public CultureInfo(int culture, bool useUserOverride) { }

	public CultureInfo(int culture) { }

	private void CheckNeutral() { }

	public virtual object Clone() { }

	private void Construct() { }

	private bool construct_internal_locale_from_lcid(int lcid) { }

	private bool construct_internal_locale_from_name(string name) { }

	internal static CultureInfo ConstructCurrentCulture() { }

	internal static CultureInfo ConstructCurrentUICulture() { }

	private void ConstructInvariant(bool read_only) { }

	private bool ConstructLocaleFromName(string name) { }

	private static Calendar CreateCalendar(int calendarType) { }

	internal static CultureInfo CreateCulture(string name, bool reference) { }

	private static Exception CreateNotFoundException(string name) { }

	public static CultureInfo CreateSpecificCulture(string name) { }

	private static CultureInfo CreateSpecificCultureFromNeutral(string name) { }

	private TextInfo CreateTextInfo(bool readOnly) { }

	public override bool Equals(object value) { }

	internal CultureData get__cultureData() { }

	internal bool get__isInherited() { }

	internal string get__name() { }

	public virtual Calendar get_Calendar() { }

	internal int get_CalendarType() { }

	public virtual CompareInfo get_CompareInfo() { }

	private static string get_current_locale_name() { }

	public static CultureInfo get_CurrentCulture() { }

	public static CultureInfo get_CurrentUICulture() { }

	public virtual DateTimeFormatInfo get_DateTimeFormat() { }

	public static CultureInfo get_DefaultThreadCurrentCulture() { }

	public static CultureInfo get_DefaultThreadCurrentUICulture() { }

	public virtual string get_EnglishName() { }

	internal bool get_HasInvariantCultureName() { }

	public static CultureInfo get_InvariantCulture() { }

	public virtual bool get_IsNeutralCulture() { }

	public bool get_IsReadOnly() { }

	public virtual int get_LCID() { }

	public virtual string get_Name() { }

	public virtual NumberFormatInfo get_NumberFormat() { }

	public virtual CultureInfo get_Parent() { }

	internal string get_SortName() { }

	internal string get_Territory() { }

	public virtual TextInfo get_TextInfo() { }

	internal static CultureInfo get_UserDefaultCulture() { }

	internal static CultureInfo get_UserDefaultUICulture() { }

	public static CultureInfo GetCultureInfo(int culture) { }

	public static CultureInfo GetCultureInfo(string name) { }

	internal static CultureInfo GetCultureInfoForUserPreferredLanguageInAppX() { }

	public static CultureInfo[] GetCultures(CultureTypes types) { }

	public virtual object GetFormat(Type formatType) { }

	public override int GetHashCode() { }

	private Data GetTextInfoData() { }

	private static void InitializeUserPreferredCultureInfoInAppX(OnCultureInfoChangedDelegate onCultureInfoChangedInAppX) { }

	private static void insert_into_shared_tables(CultureInfo c) { }

	private static CultureInfo[] internal_get_cultures(bool neutral, bool specific, bool installed) { }

	[MonoPInvokeCallback(typeof(OnCultureInfoChangedDelegate))]
	private static void OnCultureInfoChangedInAppX(string language) { }

	public static CultureInfo ReadOnly(CultureInfo ci) { }

	public virtual void set_DateTimeFormat(DateTimeFormatInfo value) { }

	public virtual void set_NumberFormat(NumberFormatInfo value) { }

	public override string ToString() { }

	internal static bool VerifyCultureName(string cultureName, bool throwException) { }

}

