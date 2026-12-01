namespace System.Collections.Generic;

public interface IReadOnlyList`1 : IEnumerable<DeviceInfo>, T, IEnumerable<EasingFunction>
{

	public TKey Item
	{
		 get { } //Length: 0
	}

	public TKey get_Item(int index) { }

}

