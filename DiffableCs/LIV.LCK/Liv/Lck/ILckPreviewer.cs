namespace Liv.Lck;

internal interface ILckPreviewer : List<Vector2>
{

	public bool IsPreviewActive
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsPreviewActive() { }

	public void set_IsPreviewActive(bool value) { }

}

