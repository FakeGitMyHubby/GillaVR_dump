namespace UnityEngine.UIElements;

public interface IUxmlFactory : IEnumerator<TSource>
{

	public VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

}

