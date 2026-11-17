namespace UnityEngine.TextCore.Text;

public static class TextEventManager
{
	public static readonly FastAction<bool, Material> MATERIAL_PROPERTY_EVENT; //Field offset: 0x0
	public static readonly FastAction<bool, Object> FONT_PROPERTY_EVENT; //Field offset: 0x8
	public static readonly FastAction<bool, Object> SPRITE_ASSET_PROPERTY_EVENT; //Field offset: 0x10
	public static readonly FastAction<bool, Object> TEXTMESHPRO_PROPERTY_EVENT; //Field offset: 0x18
	public static readonly FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT; //Field offset: 0x20
	public static readonly FastAction<bool> TEXT_STYLE_PROPERTY_EVENT; //Field offset: 0x28
	public static readonly FastAction<Object> COLOR_GRADIENT_PROPERTY_EVENT; //Field offset: 0x30
	public static readonly FastAction TMP_SETTINGS_PROPERTY_EVENT; //Field offset: 0x38
	public static readonly FastAction RESOURCE_LOAD_EVENT; //Field offset: 0x40
	public static readonly FastAction<bool, Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT; //Field offset: 0x48
	public static readonly FastAction OnPreRenderObject_Event; //Field offset: 0x50
	public static readonly FastAction<Object> TEXT_CHANGED_EVENT; //Field offset: 0x58

	private static TextEventManager() { }

	public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, Object font) { }

}

