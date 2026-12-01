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
		private Action <action>k__BackingField; //Field offset: 0x50

		public Action action
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Button() { }

		public Action get_action() { }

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

	public class Container : Widget, T
	{
		private const string k_IDToken = null; //Field offset: 0x0
		private const string k_AlternateRowColorClassName = null; //Field offset: 0x0
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x50
		private bool <alternateRowColors>k__BackingField; //Field offset: 0x58

		public bool alternateRowColors
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ObservableList<Widget> children
		{
			 get { } //Length: 8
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

		public bool get_alternateRowColors() { }

		public ObservableList<Widget> get_children() { }

		internal bool get_hideDisplayName() { }

		public override Panel get_panel() { }

		protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		public void set_alternateRowColors(bool value) { }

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
		private sealed class <>c
		{
			public static readonly <>c<TProfileId> <>9; //Field offset: 0x0
			public static Func<FieldInfo, bool> <>9__6_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <AutoFillFromType>b__6_0(FieldInfo fieldInfo) { }

		}

		internal int[] quickSeparators; //Field offset: 0x78
		private int[] m_Indexes; //Field offset: 0x80
		private Func<int> <getIndex>k__BackingField; //Field offset: 0x88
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
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal int[] indexes
		{
			 get { } //Length: 140
		}

		public Action<int> setIndex
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public EnumField() { }

		public int get_currentIndex() { }

		public Func<int> get_getIndex() { }

		internal int[] get_indexes() { }

		public Action<int> get_setIndex() { }

		internal void InitQuickSeparators() { }

		public void set_autoEnum(Type value) { }

		public void set_currentIndex(int value) { }

		public void set_getIndex(Func<int> value) { }

		public void set_setIndex(Action<int> value) { }

		public override void SetValue(int value) { }

	}

	public abstract class EnumField`1
	{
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

	public abstract class Field`1 : Widget, T, IEquatable<U>
	{
		internal static Action<string, TProfileId, TProfileId> onWidgetValueChangedAnalytic; //Field offset: 0x0
		private Func<TProfileId> <getter>k__BackingField; //Field offset: 0x0
		private Action<TProfileId> <setter>k__BackingField; //Field offset: 0x0
		public Action<Field<TProfileId>, TProfileId> onValueChanged; //Field offset: 0x0

		public Func<TProfileId> getter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Action<TProfileId> setter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		protected Field`1() { }

		internal static bool <UnityEngine.Rendering.ISupportsLegacyStateHandling.RequiresLegacyStateHandling>g__FieldsHaveISerializedDebugDisplaySettings|16_0(object obj) { }

		public Func<TProfileId> get_getter() { }

		public Action<TProfileId> get_setter() { }

		public TProfileId GetValue() { }

		public void set_getter(Func<TProfileId> value) { }

		public void set_setter(Action<TProfileId> value) { }

		public void SetValue(object value) { }

		public virtual void SetValue(TProfileId value) { }

		private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		private object UnityEngine.Rendering.DebugUI.IValueField.ValidateValue(object value) { }

		private bool UnityEngine.Rendering.ISupportsLegacyStateHandling.RequiresLegacyStateHandling() { }

		public virtual TProfileId ValidateValue(TProfileId value) { }

	}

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

	public class Foldout : Container, IEquatable<U>
	{
		private sealed class <>c__DisplayClass79_0
		{
			public string displayName; //Field offset: 0x10

			public <>c__DisplayClass79_0() { }

			internal bool <FindPanelIndex>b__0(Panel p) { }

		}

		private bool m_Opened; //Field offset: 0x59
		public bool isHeader; //Field offset: 0x5A
		public List<ContextMenuItem> contextMenuItems; //Field offset: 0x60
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
			 get { } //Length: 8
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

		public string get_documentationUrl() { }

		public bool get_isReadOnly() { }

		public bool get_opened() { }

		internal List<GUIContent> get_rowContents() { }

		public bool GetValue() { }

		public void set_columnLabels(string[] value) { }

		public void set_columnTooltips(string[] value) { }

		public void set_documentationUrl(string value) { }

		public void set_opened(bool value) { }

		public void SetValue(object value) { }

		public void SetValue(bool value) { }

		private object UnityEngine.Rendering.DebugUI.IValueField.GetValue() { }

		public object ValidateValue(object value) { }

	}

	public class HBox : Container
	{

		public HBox() { }

	}

	public class HistoryBoolField : BoolField
	{
		private List<Widget> <childWidgets>k__BackingField; //Field offset: 0x68
		private Func<bool>[] <historyGetter>k__BackingField; //Field offset: 0x70

		internal List<Widget> childWidgets
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public int historyDepth
		{
			 get { } //Length: 24
		}

		public Func<bool>[] historyGetter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public HistoryBoolField() { }

		internal List<Widget> get_childWidgets() { }

		public int get_historyDepth() { }

		public Func<bool>[] get_historyGetter() { }

		public bool GetHistoryValue(int historyIndex) { }

		private void set_childWidgets(List<Widget> value) { }

		public void set_historyGetter(Func<bool>[] value) { }

	}

	public class HistoryEnumField : EnumField
	{
		private List<Widget> <childWidgets>k__BackingField; //Field offset: 0xA0
		private Func<int>[] <historyIndexGetter>k__BackingField; //Field offset: 0xA8

		internal List<Widget> childWidgets
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public int historyDepth
		{
			 get { } //Length: 24
		}

		public Func<int>[] historyIndexGetter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public HistoryEnumField() { }

		internal List<Widget> get_childWidgets() { }

		public int get_historyDepth() { }

		public Func<int>[] get_historyIndexGetter() { }

		public int GetHistoryValue(int historyIndex) { }

		private void set_childWidgets(List<Widget> value) { }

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
		public int intStepMult; //Field offset: 0x7C
		public int incStepMult; //Field offset: 0x80

		public IntField() { }

		internal override void OnDecrement(bool fast) { }

		internal override void OnIncrement(bool fast) { }

		public override int ValidateValue(int value) { }

	}

	public interface IValueField
	{

		public object GetValue() { }

		public void SetValue(object value) { }

		public object ValidateValue(object value) { }

	}

	public class MessageBox : Widget
	{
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
		private Func<IEnumerable<Object>> <getObjects>k__BackingField; //Field offset: 0x68

		public Func<IEnumerable<Object>> getObjects
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ObjectPopupField() { }

		public Func<IEnumerable<Object>> get_getObjects() { }

		public void set_getObjects(Func<IEnumerable<Object>> value) { }

	}

	public class Panel : IEquatable<U>, T
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<bool> <>9__0_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal bool <.ctor>b__0_0() { }

		}

		private Flags <flags>k__BackingField; //Field offset: 0x10
		private string <displayName>k__BackingField; //Field offset: 0x18
		private int <groupIndex>k__BackingField; //Field offset: 0x20
		private ObservableList<Widget> <children>k__BackingField; //Field offset: 0x28
		private Action<Panel> onSetDirty; //Field offset: 0x30

		public event Action<Panel> onSetDirty
		{
			 add { } //Length: 176
			 remove { } //Length: 176
		}

		public ObservableList<Widget> children
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public string displayName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool editorForceUpdate
		{
			 get { } //Length: 8
		}

		public Flags flags
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int groupIndex
		{
			 get { } //Length: 8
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

		public void add_onSetDirty(Action<Panel> value) { }

		public ObservableList<Widget> get_children() { }

		public string get_displayName() { }

		public bool get_editorForceUpdate() { }

		public Flags get_flags() { }

		public int get_groupIndex() { }

		public bool get_isEditorOnly() { }

		public bool get_isInactiveInEditor() { }

		public bool get_isRuntimeOnly() { }

		public string get_queryPath() { }

		protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		public void remove_onSetDirty(Action<Panel> value) { }

		private void set_children(ObservableList<Widget> value) { }

		public void set_displayName(string value) { }

		public void set_flags(Flags value) { }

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

		internal static float <FormatString>g__Remap01|2_0(float v, float x0, float y0) { }

		public override string FormatString(object value) { }

	}

	public class RenderingLayerField : T
	{
		public class Row : Container
		{
			private bool <opened>k__BackingField; //Field offset: 0x59

			public bool opened
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public Row() { }

			public bool get_opened() { }

			public void set_opened(bool value) { }

		}

		private static readonly NameAndTooltip s_RenderingLayerColors; //Field offset: 0x0
		private string[] m_RenderingLayersNames; //Field offset: 0x68
		private int m_DefinedRenderingLayersCount; //Field offset: 0x70
		private ObservableList<Widget> m_RenderingLayersColors; //Field offset: 0x78
		private Func<int, Vector4> <getRenderingLayerColor>k__BackingField; //Field offset: 0x80
		private Action<Vector4, int> <setRenderingLayerColor>k__BackingField; //Field offset: 0x88

		public ObservableList<Widget> children
		{
			 get { } //Length: 112
		}

		public Func<int, Vector4> getRenderingLayerColor
		{
			 get { } //Length: 8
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
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private static RenderingLayerField() { }

		public RenderingLayerField() { }

		internal override void GenerateQueryPath() { }

		public ObservableList<Widget> get_children() { }

		public Func<int, Vector4> get_getRenderingLayerColor() { }

		private int get_maxRenderingLayerCount() { }

		public string[] get_renderingLayersNames() { }

		public Action<Vector4, int> get_setRenderingLayerColor() { }

		private void Resize() { }

		public void set_getRenderingLayerColor(Func<int, Vector4> value) { }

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

		public bool[] VisibleColumns
		{
			 get { } //Length: 576
		}

		public Table() { }

		public bool[] get_VisibleColumns() { }

		public bool GetColumnVisibility(int index) { }

		protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e) { }

		public void SetColumnVisibility(int index, bool visible) { }

	}

	public class UIntField
	{
		public Func<uint> min; //Field offset: 0x68
		public Func<uint> max; //Field offset: 0x70
		public uint incStep; //Field offset: 0x78
		public uint intStepMult; //Field offset: 0x7C
		public uint incStepMult; //Field offset: 0x80

		public UIntField() { }

		internal override void OnDecrement(bool fast) { }

		internal override void OnIncrement(bool fast) { }

		public override uint ValidateValue(uint value) { }

	}

	public class Value : Widget
	{
		private bool <isHeader>k__BackingField; //Field offset: 0x50
		private Func<object> <getter>k__BackingField; //Field offset: 0x58
		public float refreshRate; //Field offset: 0x60
		public string formatString; //Field offset: 0x68

		public Func<object> getter
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool isHeader
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Value() { }

		public virtual string FormatString(object value) { }

		public Func<object> get_getter() { }

		public bool get_isHeader() { }

		public virtual object GetValue() { }

		public void set_getter(Func<object> value) { }

		public void set_isHeader(bool value) { }

	}

	public class ValueTuple : Widget
	{
		internal const int k_LabelWidthEditor = null; //Field offset: 0x0
		internal const int k_LabelWidthRuntime = null; //Field offset: 0x0
		private bool <isHeader>k__BackingField; //Field offset: 0x50
		public Value[] values; //Field offset: 0x58
		public int pinnedElementIndex; //Field offset: 0x60

		public bool isHeader
		{
			 get { } //Length: 8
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

		public bool get_isHeader() { }

		public int get_numElements() { }

		public float get_refreshRate() { }

		internal static int GetLabelWidth(Context ctx) { }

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

		private int <order>k__BackingField; //Field offset: 0x10
		protected Panel m_Panel; //Field offset: 0x18
		protected IContainer m_Parent; //Field offset: 0x20
		private Flags <flags>k__BackingField; //Field offset: 0x28
		private string <displayName>k__BackingField; //Field offset: 0x30
		private string <tooltip>k__BackingField; //Field offset: 0x38
		private string <queryPath>k__BackingField; //Field offset: 0x40
		public Func<bool> isHiddenCallback; //Field offset: 0x48

		public string displayName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Flags flags
		{
			 get { } //Length: 8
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
			 get { } //Length: 8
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
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public string tooltip
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		protected Widget() { }

		internal virtual void GenerateQueryPath() { }

		public string get_displayName() { }

		public Flags get_flags() { }

		public bool get_isEditorOnly() { }

		public bool get_isHidden() { }

		public bool get_isInactiveInEditor() { }

		public bool get_isRuntimeOnly() { }

		public int get_order() { }

		public virtual Panel get_panel() { }

		public virtual IContainer get_parent() { }

		public string get_queryPath() { }

		public string get_tooltip() { }

		internal virtual void OnDecrement(bool fast) { }

		internal virtual void OnIncrement(bool fast) { }

		public void set_displayName(string value) { }

		public void set_flags(Flags value) { }

		public void set_nameAndTooltip(NameAndTooltip value) { }

		public void set_order(int value) { }

		internal virtual void set_panel(Panel value) { }

		internal virtual void set_parent(IContainer value) { }

		private void set_queryPath(string value) { }

		public void set_tooltip(string value) { }

	}


	public DebugUI() { }

}

