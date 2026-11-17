namespace Oculus.Platform;

public static class AssetFile
{
	public delegate Callback
	{

		public Callback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Message message, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(Message message) { }

	}


	public static Request<AssetFileDeleteResult> Delete(ulong assetFileID) { }

	public static Request<AssetFileDeleteResult> DeleteById(ulong assetFileID) { }

	public static Request<AssetFileDeleteResult> DeleteByName(string assetFileName) { }

	public static Request<AssetFileDownloadResult> Download(ulong assetFileID) { }

	public static Request<AssetFileDownloadResult> DownloadById(ulong assetFileID) { }

	public static Request<int> DownloadByIdList(ulong[] assetFileIdList) { }

	public static Request<AssetFileDownloadResult> DownloadByName(string assetFileName) { }

	public static Request<int> DownloadByNameList(string[] assetFileNameList) { }

	public static Request<AssetFileDownloadCancelResult> DownloadCancel(ulong assetFileID) { }

	public static Request<AssetFileDownloadCancelResult> DownloadCancelById(ulong assetFileID) { }

	public static Request<AssetFileDownloadCancelResult> DownloadCancelByName(string assetFileName) { }

	public static Request<AssetDetailsList> GetList() { }

	public static Request<AssetDetailsList> GetNextAssetDetailsListPage(AssetDetailsList list) { }

	public static Request<AssetDetailsList> GetPreviousAssetDetailsListPage(AssetDetailsList list) { }

	public static void SetDownloadUpdateNotificationCallback(Callback<AssetFileDownloadUpdate> callback) { }

	public static Request<AssetDetails> Status(ulong assetFileID) { }

	public static Request<AssetDetails> StatusById(ulong assetFileID) { }

	public static Request<AssetDetails> StatusByName(string assetFileName) { }

}

