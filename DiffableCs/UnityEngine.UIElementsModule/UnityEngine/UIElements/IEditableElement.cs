namespace UnityEngine.UIElements;

internal interface IEditableElement
{

	internal Action editingEnded
	{
		 get { } //Length: 0
	}

	internal Action editingStarted
	{
		 get { } //Length: 0
	}

	internal Action get_editingEnded() { }

	internal Action get_editingStarted() { }

}

