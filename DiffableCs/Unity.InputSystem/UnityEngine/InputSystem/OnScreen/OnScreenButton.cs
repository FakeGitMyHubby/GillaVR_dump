namespace UnityEngine.InputSystem.OnScreen;

public class OnScreenButton : OnScreenControl, IEquatable<JsonValue>, T, IEquatable<Brick>
{
	private string m_ControlPath; //Field offset: 0x38

	protected override string controlPathInternal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public OnScreenButton() { }

	protected override string get_controlPathInternal() { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	protected override void set_controlPathInternal(string value) { }

}

