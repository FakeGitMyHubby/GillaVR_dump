namespace UnityEngine.UIElements;

internal interface IVisualElementChangeProcessor
{

	public void BeginProcessing(BaseVisualElementPanel panel) { }

	public void EndProcessing(BaseVisualElementPanel panel) { }

	public void ProcessChanges(BaseVisualElementPanel panel, AuthoringChanges changes) { }

}

