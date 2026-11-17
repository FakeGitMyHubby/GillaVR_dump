namespace UnityEngine;

[NativeClass("UI::CanvasGroup")]
[NativeHeader("Modules/UI/CanvasGroup.h")]
[UIModuleHelpURL("class-CanvasGroup")]
public sealed class CanvasGroup : Behaviour, IEquatable<VolumeParameter<TextureCurve>>
{

	[NativeProperty("Alpha", False, 0)]
	public float alpha
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[NativeProperty("BlocksRaycasts", False, 0)]
	public bool blocksRaycasts
	{
		 get { } //Length: 120
	}

	[NativeProperty("IgnoreParentGroups", False, 0)]
	public bool ignoreParentGroups
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[NativeProperty("Interactable", False, 0)]
	public bool interactable
	{
		 get { } //Length: 120
	}

	public CanvasGroup() { }

	public float get_alpha() { }

	private static float get_alpha_Injected(nint _unity_self) { }

	public bool get_blocksRaycasts() { }

	private static bool get_blocksRaycasts_Injected(nint _unity_self) { }

	public bool get_ignoreParentGroups() { }

	private static bool get_ignoreParentGroups_Injected(nint _unity_self) { }

	public bool get_interactable() { }

	private static bool get_interactable_Injected(nint _unity_self) { }

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	public void set_alpha(float value) { }

	private static void set_alpha_Injected(nint _unity_self, float value) { }

	public void set_ignoreParentGroups(bool value) { }

	private static void set_ignoreParentGroups_Injected(nint _unity_self, bool value) { }

}

