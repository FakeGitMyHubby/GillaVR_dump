namespace UnityEngine.Rendering;

public class DebugUI
{
	public class BitField
	{
		private Type m_EnumType; //Field offset: 0x78

		public Type enumType
		{
			 get { } //Length: 8
			 set { } //Length: 304
		}

		public BitField() { }

		public Type get_enumType() { }

		public void set_enumType(Type value) { }

	}

	public class BoolField
	{

		public BoolField() { }

	}

	public class Button : Widget
	{
		[CompilerGenerated]
		private Action <action>k__BackingField; //Field offset: 0x50

		public Action action
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Button() { }

		[CompilerGenerated]
		public Action get_action() { }

		[CompilerGenerated]
		public void set_action(Action value) { }

	}

	public class CameraSelector : ObjectPopupField
	{
		private Camera[] m_CamerasArray; //Field offset: 0x70
		private List<Camera> m_Cameras; //Field offset: 0x78

		private IEnumerable<Camera> cameras
		{
			 get { } //Length: 564
		}

		public CameraSelector() { }

		[CompilerGenerated]
		private IEnumerable<Object> <.ctor>b__0_0() { }

		private IEnumerable<Camera> get_cameras() { }

	}

	public class ColorField
	{
		public bool hdr; //Field offset: 0x68
		public bool showAlpha; //Field offset: 0x69
		public bool showPicker; //Field offset: 0x6A
		public float incStep; //Field offset: 0x6C
		public float incStepMult; //Field offset: 0x70
		public int decimals; //Field offset: 0x74

		public ColorField() { }

		public override Color ValidateValue(Color value) { }

	}

	public class Container : Widget, T6
	{
		private const string k_IDToken = null; //Field offset: 0x0
		private const string k_AlternateRowColorClassName = null; //Field offset: 0x0
		[CompilerGenerated]
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private bool <alternateRowColors>k__BackingField; //Field offset: 0x58

		public bool alternateRowColors
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public ObservableList<Widget> children
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		internal bool hideDisplayName
		{
			 get { } //Length: 116
		}

		public override Panel panel
		{
			 get { } //Length: 8
			internal set { } //Length: 204
		}

		public Container() { }

		public Container(string id) { }

		public Container(string displayName, ObservableList<Widget> children) { }

		internal override void GenerateQueryPath() { }

		[CompilerGenerated]
		public bool get_alternateRowColors() { }

		[CompilerGenerated]
		public ObservableList<Widget> get_children() { }

		internal bool get_hideDisplayName() { }

		public override Panel get_panel() { }

		protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[CompilerGenerated]
		public void set_alternateRowColors(bool value) { }

		[CompilerGenerated]
		private void set_children(ObservableList<Widget> value) { }

		internal override void set_panel(Panel value) { }

	}

	public enum Context : int
	{
		Invalid = null,
		Editor = null,
		Runtime = null,
		RuntimePersistent = null,
		Count = null,
	}

	public class EnumField
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T> <>9; //Field offset: 0x0
			public static Func<FieldInfo, bool> <>9__6_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <AutoFillFromType>b__6_0(FieldInfo fieldInfo) { }

		}

		internal int[] quickSeparators; //Field offset: 0x78
		private int[] m_Indexes; //Field offset: 0x80
		[CompilerGenerated]
		private Func<int> <getIndex>k__BackingField; //Field offset: 0x88
		[CompilerGenerated]
		private Action<int> <setIndex>k__BackingField; //Field offset: 0x90
		private Type m_Type; //Field offset: 0x98

		public Type autoEnum
		{
			 set { } //Length: 184
		}

		public int currentIndex
		{
			 get { } //Length: 32
			 set { } //Length: 32
		}

		public Func<int> getIndex
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		internal int[] indexes
		{
			 get { } //Length: 140
		}

		public Action<int> setIndex
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public EnumField() { }

		public int get_currentIndex() { }

		[CompilerGenerated]
		public Func<int> get_getIndex() { }

		internal int[] get_indexes() { }

		[CompilerGenerated]
		public Action<int> get_setIndex() { }

		internal void InitQuickSeparators() { }

		public void set_autoEnum(Type value) { }

		public void set_currentIndex(int value) { }

		[CompilerGenerated]
		public void set_getIndex(Func<int> value) { }

		[CompilerGenerated]
		public void set_setIndex(Action<int> value) { }

		public override void SetValue(int value) { }

	}

	public abstract class EnumField`1
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public int index; //Field offset: 0x10
			public RenderingLayerField <>4__this; //Field offset: 0x18

			public <>c__DisplayClass5_0() { }

			internal Color <Resize>b__0() { }

			internal void <Resize>b__1(Color value) { }

		}

		private static Regex s_NicifyRegEx; //Field offset: 0x0
		private int[] m_EnumValues; //Field offset: 0x0
		public GUIContent[] enumNames; //Field offset: 0x0

		public int[] enumValues
		{
			 get { } //Length: 8
			 set { } //Length: 404
		}

		private static EnumField`1() { }

		protected EnumField`1() { }

		protected void AutoFillFromType(Type enumType, bool removeZeroElement = null) { }

		public int[] get_enumValues() { }

		public void set_enumValues(int[] value) { }

	}

	public abstract class Field`1 : Widget, T8, T
	{
		internal static Action<string, T, T> onWidgetValueChangedAnalytic; //Field offset: 0x0
		[CompilerGenerated]
		private Func<T> <getter>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Action<T> <setter>k__BackingField; //Field offset: 0x0
		public Action<Field<T>, T> onValueChanged; //Field offset: 0x0

		public Func<T> getter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Action<T> setter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		protected Field`1() { }

		[CompilerGenerated]
		internal static bool <UnityEngine.Rendering.ISupportsLegacyStateHandling.RequiresLegacyStateHandling>g__FieldsHaveISerializedDebugDisplaySettings|16_0(object obj) { }

		[CompilerGenerated]
		public Func<T> get_getter() { }

		[CompilerGenerated]
		public Action<T> get_setter() { }

		public T GetValue() { }

		[CompilerGenerated]
		public void set_getter(Func<T> value) { }

		[CompilerGenerated]
		public void set_setter(Action<T> value) { }

		public void SetValue(object value) { }

		public virtual void SetValue(T value) { }

		private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		private object UnityEngine.Rendering.DebugUI.IValueField.ValidateValue(object value) { }

		private bool UnityEngine.Rendering.ISupportsLegacyStateHandling.RequiresLegacyStateHandling() { }

		public virtual T ValidateValue(T value) { }

	}

	[Flags]
	public enum Flags : int
	{
		None = null,
		EditorOnly = null,
		RuntimeOnly = null,
		EditorForceUpdate = null,
		FrequentlyUsed = null,
	}

	public class FloatField
	{
		public Func<float> min; //Field offset: 0x68
		public Func<float> max; //Field offset: 0x70
		public float incStep; //Field offset: 0x78
		public float incStepMult; //Field offset: 0x7C
		public int decimals; //Field offset: 0x80

		public FloatField() { }

		public override float ValidateValue(float value) { }

	}

	public class Foldout : Container, T
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass79_0
		{
			public string displayName; //Field offset: 0x10

			public <>c__DisplayClass79_0() { }

			internal bool <FindPanelIndex>b__0(Panel p) { }

		}

		private bool m_Opened; //Field offset: 0x59
		public bool isHeader; //Field offset: 0x5A
		public List<ContextMenuItem> contextMenuItems; //Field offset: 0x60
		[CompilerGenerated]
		private string <documentationUrl>k__BackingField; //Field offset: 0x68
		private bool m_Dirty; //Field offset: 0x70
		private string[] m_ColumnLabels; //Field offset: 0x78
		private string[] m_ColumnTooltips; //Field offset: 0x80
		private List<GUIContent> m_RowContents; //Field offset: 0x88

		public string[] columnLabels
		{
			 get { } //Length: 8
			 set { } //Length: 36
		}

		public string[] columnTooltips
		{
			 get { } //Length: 8
			 set { } //Length: 36
		}

		public string documentationUrl
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool isReadOnly
		{
			 get { } //Length: 8
		}

		public bool opened
		{
			 get { } //Length: 8
			 set { } //Length: 32
		}

		internal List<GUIContent> rowContents
		{
			 get { } //Length: 684
		}

		public Foldout(string displayName, ObservableList<Widget> children, string[] columnLabels = null, string[] columnTooltips = null) { }

		public Foldout() { }

		public string[] get_columnLabels() { }

		public string[] get_columnTooltips() { }

		[CompilerGenerated]
		public string get_documentationUrl() { }

		public bool get_isReadOnly() { }

		public bool get_opened() { }

		internal List<GUIContent> get_rowContents() { }

		public bool GetValue() { }

		public void set_columnLabels(string[] value) { }

		public void set_columnTooltips(string[] value) { }

		[CompilerGenerated]
		public void set_documentationUrl(string value) { }

		public void set_opened(bool value) { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public void SetValue(object value) { }

		public void SetValue(bool value) { }

		private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public object ValidateValue(object value) { }

	}

	public class HBox : Container
	{

		public HBox() { }

	}

	public class HistoryBoolField : BoolField
	{
		[CompilerGenerated]
		private List<Widget> <childWidgets>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private Func<bool>[] <historyGetter>k__BackingField; //Field offset: 0x70

		internal List<Widget> childWidgets
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int historyDepth
		{
			 get { } //Length: 24
		}

		public Func<bool>[] historyGetter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public HistoryBoolField() { }

		[CompilerGenerated]
		internal List<Widget> get_childWidgets() { }

		public int get_historyDepth() { }

		[CompilerGenerated]
		public Func<bool>[] get_historyGetter() { }

		public bool GetHistoryValue(int historyIndex) { }

		[CompilerGenerated]
		private void set_childWidgets(List<Widget> value) { }

		[CompilerGenerated]
		public void set_historyGetter(Func<bool>[] value) { }

	}

	public class HistoryEnumField : EnumField
	{
		[CompilerGenerated]
		private List<Widget> <childWidgets>k__BackingField; //Field offset: 0xA0
		[CompilerGenerated]
		private Func<int>[] <historyIndexGetter>k__BackingField; //Field offset: 0xA8

		internal List<Widget> childWidgets
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int historyDepth
		{
			 get { } //Length: 24
		}

		public Func<int>[] historyIndexGetter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public HistoryEnumField() { }

		[CompilerGenerated]
		internal List<Widget> get_childWidgets() { }

		public int get_historyDepth() { }

		[CompilerGenerated]
		public Func<int>[] get_historyIndexGetter() { }

		public int GetHistoryValue(int historyIndex) { }

		[CompilerGenerated]
		private void set_childWidgets(List<Widget> value) { }

		[CompilerGenerated]
		public void set_historyIndexGetter(Func<int>[] value) { }

	}

	public interface IContainer
	{

		public ObservableList<Widget> children
		{
			 get { } //Length: 0
		}

		public string displayName
		{
			 get { } //Length: 0
			 set { } //Length: 0
		}

		public string queryPath
		{
			 get { } //Length: 0
		}

		public ObservableList<Widget> get_children() { }

		public string get_displayName() { }

		public string get_queryPath() { }

		public void set_displayName(string value) { }

	}

	public class IntField
	{
		public Func<int> min; //Field offset: 0x68
		public Func<int> max; //Field offset: 0x70
		public int incStep; //Field offset: 0x78
		[Obsolete("Use incStepMult instead #from(6000.5) (UnityUpgradable) -> incStepMult")]
		public int intStepMult; //Field offset: 0x7C
		public int incStepMult; //Field offset: 0x80

		public IntField() { }

		internal override void OnDecrement(bool fast) { }

		internal override void OnIncrement(bool fast) { }

		public override int ValidateValue(int value) { }

	}

	[Obsolete("This interface is no longer used. #from(6000.5)")]
	public interface IValueField
	{

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public object GetValue() { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public void SetValue(object value) { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public object ValidateValue(object value) { }

	}

	public class MessageBox : Widget
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<GUIContent, string> <>9__18_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal string <InitQuickSeparators>b__18_0(GUIContent x) { }

		}

		public Style style; //Field offset: 0x50
		public Func<string> messageCallback; //Field offset: 0x58

		public string message
		{
			 get { } //Length: 32
		}

		public MessageBox() { }

		public string get_message() { }

	}

	public struct NameAndTooltip
	{
		public string name; //Field offset: 0x0
		public string tooltip; //Field offset: 0x8

	}

	public class ObjectField
	{
		public Type type; //Field offset: 0x68

		public ObjectField() { }

	}

	public class ObjectListField
	{
		public Type type; //Field offset: 0x68
		internal bool trimTrailingNulls; //Field offset: 0x70

		public ObjectListField() { }

	}

	public class ObjectPopupField
	{
		[CompilerGenerated]
		private Func<IEnumerable<Object>> <getObjects>k__BackingField; //Field offset: 0x68

		public Func<IEnumerable<Object>> getObjects
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public ObjectPopupField() { }

		[CompilerGenerated]
		public Func<IEnumerable<Object>> get_getObjects() { }

		[CompilerGenerated]
		public void set_getObjects(Func<IEnumerable<Object>> value) { }

	}

	public class Panel : T, T8
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<bool> <>9__0_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal bool <.ctor>b__0_0() { }

		}

		[CompilerGenerated]
		private Flags <flags>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private string <displayName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <groupIndex>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private Action<Panel> onSetDirty; //Field offset: 0x30

		public event Action<Panel> onSetDirty
		{
			[CompilerGenerated]
			 add { } //Length: 176
			[CompilerGenerated]
			 remove { } //Length: 176
		}

		public ObservableList<Widget> children
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public string displayName
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		[Obsolete("This is no longer used. #from(6000.5)")]
		public bool editorForceUpdate
		{
			 get { } //Length: 8
		}

		public Flags flags
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int groupIndex
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool isEditorOnly
		{
			 get { } //Length: 12
		}

		public bool isInactiveInEditor
		{
			 get { } //Length: 112
		}

		public bool isRuntimeOnly
		{
			 get { } //Length: 12
		}

		public string queryPath
		{
			 get { } //Length: 8
		}

		public Panel() { }

		[CompilerGenerated]
		public void add_onSetDirty(Action<Panel> value) { }

		[CompilerGenerated]
		public ObservableList<Widget> get_children() { }

		[CompilerGenerated]
		public string get_displayName() { }

		public bool get_editorForceUpdate() { }

		[CompilerGenerated]
		public Flags get_flags() { }

		[CompilerGenerated]
		public int get_groupIndex() { }

		public bool get_isEditorOnly() { }

		public bool get_isInactiveInEditor() { }

		public bool get_isRuntimeOnly() { }

		public string get_queryPath() { }

		protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[CompilerGenerated]
		public void remove_onSetDirty(Action<Panel> value) { }

		[CompilerGenerated]
		private void set_children(ObservableList<Widget> value) { }

		[CompilerGenerated]
		public void set_displayName(string value) { }

		[CompilerGenerated]
		public void set_flags(Flags value) { }

		[CompilerGenerated]
		public void set_groupIndex(int value) { }

		public void SetDirty() { }

		private int System.IComparable<UnityEngine.Rendering.DebugUI.Panel>.CompareTo(Panel other) { }

		internal bool TryFindChild(string childDisplayName, out T foundChild) { }

	}

	public class ProgressBarValue : Value
	{
		public float min; //Field offset: 0x70
		public float max; //Field offset: 0x74

		public ProgressBarValue() { }

		[CompilerGenerated]
		internal static float <FormatString>g__Remap01|2_0(float v, float x0, float y0) { }

		public override string FormatString(object value) { }

	}

	public class RenderingLayerField : T8
	{
		public class Row : Container
		{
			[CompilerGenerated]
			private bool <opened>k__BackingField; //Field offset: 0x59

			[Obsolete("This class no longer inherits from Foldout, but from Container. This field is kept for compatibility but it no longer does anything. #from(6000.5)")]
			public bool opened
			{
				[CompilerGenerated]
				 get { } //Length: 8
				[CompilerGenerated]
				 set { } //Length: 8
			}

			public Row() { }

			[CompilerGenerated]
			public bool get_opened() { }

			[CompilerGenerated]
			public void set_opened(bool value) { }

		}

		private static readonly NameAndTooltip s_RenderingLayerColors; //Field offset: 0x0
		private string[] m_RenderingLayersNames; //Field offset: 0x68
		private int m_DefinedRenderingLayersCount; //Field offset: 0x70
		private ObservableList<Widget> m_RenderingLayersColors; //Field offset: 0x78
		[CompilerGenerated]
		private Func<int, Vector4> <getRenderingLayerColor>k__BackingField; //Field offset: 0x80
		[CompilerGenerated]
		private Action<Vector4, int> <setRenderingLayerColor>k__BackingField; //Field offset: 0x88

		public ObservableList<Widget> children
		{
			 get { } //Length: 112
		}

		public Func<int, Vector4> getRenderingLayerColor
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		private int maxRenderingLayerCount
		{
			 get { } //Length: 80
		}

		public string[] renderingLayersNames
		{
			 get { } //Length: 112
		}

		public Action<Vector4, int> setRenderingLayerColor
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		private static RenderingLayerField() { }

		public RenderingLayerField() { }

		internal override void GenerateQueryPath() { }

		public ObservableList<Widget> get_children() { }

		[CompilerGenerated]
		public Func<int, Vector4> get_getRenderingLayerColor() { }

		private int get_maxRenderingLayerCount() { }

		public string[] get_renderingLayersNames() { }

		[CompilerGenerated]
		public Action<Vector4, int> get_setRenderingLayerColor() { }

		private void Resize() { }

		[CompilerGenerated]
		public void set_getRenderingLayerColor(Func<int, Vector4> value) { }

		[CompilerGenerated]
		public void set_setRenderingLayerColor(Action<Vector4, int> value) { }

	}

	public class RuntimeDebugShadersMessageBox : MessageBox
	{
		public enum Style : int
		{
			None = null,
			Info = null,
			Warning = null,
			Error = null,
		}


		public RuntimeDebugShadersMessageBox() { }

	}

	public class Table : Container
	{
		public struct ContextMenuItem
		{
			public string displayName; //Field offset: 0x0
			public Action action; //Field offset: 0x8

		}

		public bool isReadOnly; //Field offset: 0x59
		public bool displayRowNames; //Field offset: 0x5A
		private bool[] m_Header; //Field offset: 0x60

		[Obsolete("This property is no longer used. #from(6000.5)")]
		public bool[] VisibleColumns
		{
			 get { } //Length: 576
		}

		public Table() { }

		public bool[] get_VisibleColumns() { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public bool GetColumnVisibility(int index) { }

		protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		[Obsolete("This method is no longer used. #from(6000.5)")]
		public void SetColumnVisibility(int index, bool visible) { }

	}

	public class UIntField
	{
		public Func<uint> min; //Field offset: 0x68
		public Func<uint> max; //Field offset: 0x70
		public uint incStep; //Field offset: 0x78
		[Obsolete("Use incStepMult instead #from(6000.5) (UnityUpgradable) -> incStepMult")]
		public uint intStepMult; //Field offset: 0x7C
		public uint incStepMult; //Field offset: 0x80

		public UIntField() { }

		internal override void OnDecrement(bool fast) { }

		internal override void OnIncrement(bool fast) { }

		public override uint ValidateValue(uint value) { }

	}

	public class Value : Widget
	{
		[CompilerGenerated]
		private bool <isHeader>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private Func<object> <getter>k__BackingField; //Field offset: 0x58
		public float refreshRate; //Field offset: 0x60
		public string formatString; //Field offset: 0x68

		public Func<object> getter
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool isHeader
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Value() { }

		public virtual string FormatString(object value) { }

		[CompilerGenerated]
		public Func<object> get_getter() { }

		[CompilerGenerated]
		public bool get_isHeader() { }

		public virtual object GetValue() { }

		[CompilerGenerated]
		public void set_getter(Func<object> value) { }

		[CompilerGenerated]
		public void set_isHeader(bool value) { }

	}

	public class ValueTuple : Widget
	{
		internal const int k_LabelWidthEditor = null; //Field offset: 0x0
		internal const int k_LabelWidthRuntime = null; //Field offset: 0x0
		[CompilerGenerated]
		private bool <isHeader>k__BackingField; //Field offset: 0x50
		public Value[] values; //Field offset: 0x58
		public int pinnedElementIndex; //Field offset: 0x60

		public bool isHeader
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int numElements
		{
			 get { } //Length: 24
		}

		public float refreshRate
		{
			 get { } //Length: 52
		}

		public ValueTuple() { }

		[CompilerGenerated]
		public bool get_isHeader() { }

		public int get_numElements() { }

		public float get_refreshRate() { }

		internal static int GetLabelWidth(Context ctx) { }

		[CompilerGenerated]
		public void set_isHeader(bool value) { }

	}

	public class VBox : Container
	{

		public VBox() { }

	}

	public class Vector2Field
	{

		public Vector2Field() { }

	}

	public class Vector3Field
	{

		public Vector3Field() { }

	}

	public class Vector4Field
	{

		public Vector4Field() { }

	}

	public abstract class VectorField`1
	{
		public float incStep; //Field offset: 0x0
		public float incStepMult; //Field offset: 0x0
		public int decimals; //Field offset: 0x0

		protected VectorField`1() { }

	}

	public abstract class Widget
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Comparison<Widget> <>9__29_0; //Field offset: 0x8
			public static Action<Panel> <>9__29_1; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal int <.ctor>b__29_0(Widget widget, Widget widget1) { }

			internal void <.ctor>b__29_1(Panel <p0>) { }

		}

		[CompilerGenerated]
		private int <order>k__BackingField; //Field offset: 0x10
		protected Panel m_Panel; //Field offset: 0x18
		protected IContainer m_Parent; //Field offset: 0x20
		[CompilerGenerated]
		private Flags <flags>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private string <displayName>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private string <tooltip>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private string <queryPath>k__BackingField; //Field offset: 0x40
		public Func<bool> isHiddenCallback; //Field offset: 0x48

		public string displayName
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public Flags flags
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public bool isEditorOnly
		{
			 get { } //Length: 12
		}

		public bool isHidden
		{
			 get { } //Length: 32
		}

		public bool isInactiveInEditor
		{
			 get { } //Length: 112
		}

		public bool isRuntimeOnly
		{
			 get { } //Length: 12
		}

		public NameAndTooltip nameAndTooltip
		{
			 set { } //Length: 48
		}

		public int order
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public virtual Panel panel
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public virtual IContainer parent
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public string queryPath
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public string tooltip
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		protected Widget() { }

		internal virtual void GenerateQueryPath() { }

		[CompilerGenerated]
		public string get_displayName() { }

		[CompilerGenerated]
		public Flags get_flags() { }

		public bool get_isEditorOnly() { }

		public bool get_isHidden() { }

		public bool get_isInactiveInEditor() { }

		public bool get_isRuntimeOnly() { }

		[CompilerGenerated]
		public int get_order() { }

		public virtual Panel get_panel() { }

		public virtual IContainer get_parent() { }

		[CompilerGenerated]
		public string get_queryPath() { }

		[CompilerGenerated]
		public string get_tooltip() { }

		internal virtual void OnDecrement(bool fast) { }

		internal virtual void OnIncrement(bool fast) { }

		[CompilerGenerated]
		public void set_displayName(string value) { }

		[CompilerGenerated]
		public void set_flags(Flags value) { }

		public void set_nameAndTooltip(NameAndTooltip value) { }

		[CompilerGenerated]
		public void set_order(int value) { }

		internal virtual void set_panel(Panel value) { }

		internal virtual void set_parent(IContainer value) { }

		[CompilerGenerated]
		private void set_queryPath(string value) { }

		[CompilerGenerated]
		public void set_tooltip(string value) { }

	}


	public DebugUI() { }

}

