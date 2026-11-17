namespace System.Data;

internal sealed class RelatedView : DataView, FixedAttachmentArray<StoreAudit>
{
	private readonly Nullable<DataKey> _parentKey; //Field offset: 0xD0
	private readonly DataKey _childKey; //Field offset: 0xE0
	private readonly DataRowView _parentRowView; //Field offset: 0xE8
	private readonly object[] _filterValues; //Field offset: 0xF0

	public RelatedView(DataColumn[] columns, object[] values) { }

	public RelatedView(DataRowView parentRowView, DataKey parentKey, DataColumn[] childKeyColumns) { }

	public override DataRowView AddNew() { }

	internal override IFilter GetFilter() { }

	private object[] GetParentValues() { }

	public bool Invoke(DataRow row, DataRowVersion version) { }

	internal override void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter) { }

}

