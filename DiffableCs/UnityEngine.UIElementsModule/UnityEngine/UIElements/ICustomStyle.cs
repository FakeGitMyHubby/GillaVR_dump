namespace UnityEngine.UIElements;

public interface ICustomStyle
{

	public bool TryGetValue(CustomStyleProperty<float> property, out float value) { }

	public bool TryGetValue(CustomStyleProperty<Color> property, out Color value) { }

}

