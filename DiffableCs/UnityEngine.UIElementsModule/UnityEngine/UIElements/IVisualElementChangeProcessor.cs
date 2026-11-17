namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
internal interface IVisualElementChangeProcessor
{

	public void BeginProcessing(BaseVisualElementPanel panel) { }

	public void EndProcessing(BaseVisualElementPanel panel) { }

	public void ProcessChanges(BaseVisualElementPanel panel, AuthoringChanges changes) { }

}

