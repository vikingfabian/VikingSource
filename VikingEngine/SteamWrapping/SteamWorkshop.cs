using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using System.Text;
using VikingEngine.Core.DSSWars.UserGeneratedContent;
using VikingEngine.DataStream;
using VikingEngine.DSSWars;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;

namespace VikingEngine.SteamWrapping
{
    public enum WorkshopUploadState
    {
        None,
        Uploading,
        Completed,
        Failed
    }

    /// <summary>
    /// Represents a method that handles the result of loading subscribed workshop items.
    /// </summary>Whether the subscribed workshop items loaded successfully.The subscribed workshop items loaded.The total number of pages available.
    public delegate void OnSubscribedItemsLoaded(bool success, List<SubscribedWorkshopItem> items, int totalPages);
    public delegate void OnUploadComplete(bool success, object tag);
    
    partial class SteamManager
    {
        WorkshopItem workShopItem;
        public WorkshopUploadState workshopUploadState = WorkshopUploadState.None;
        private CallResult<CreateItemResult_t> _createItemResult;
        private CallResult<SubmitItemUpdateResult_t> _submitItemUpdateResult;

        private UGCUpdateHandle_t updateHandle = UGCUpdateHandle_t.Invalid;
        private bool _isUploading = false;

        private CallResult<SteamUGCQueryCompleted_t> _queryCompletedResult;
        private OnSubscribedItemsLoaded _onSubscribedItemsLoaded;
        OnUploadComplete _onUploadComplete;
        object _onUploadCompleteTag;

        bool displayAfterUpload = true;
        public bool isBugReport = false;
        public bool DisplayAfterUploadProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                displayAfterUpload = value;
            }
            return displayAfterUpload;
        }
        public bool BugReportProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                isBugReport = value;
            }
            return isBugReport;
        }

        PublishedFileId_t previusUpload = PublishedFileId_t.Invalid;

        void initWorkShop()
        {
            _createItemResult = CallResult<CreateItemResult_t>.Create(OnItemCreated);
            _submitItemUpdateResult = CallResult<SubmitItemUpdateResult_t>.Create(OnItemSubmitted);

            _queryCompletedResult = CallResult<SteamUGCQueryCompleted_t>.Create(OnSubscribedQueryCompleted);
        }
        public void OpenWorkshopFilteredByTag(string tag)
        {
           
            // Construct the community URL. 
            // Uri.EscapeDataString ensures tags with spaces (e.g., "Custom Models") won't break the URL.
            string url = $"https://steamcommunity.com/workshop/browse/?appid={applicationSettings.appId}&requiredtags[]={Uri.EscapeDataString(tag)}";

            // Pushes the URL to the Steam Overlay web browser.
            // Note: If the user has disabled the Steam Overlay in their client settings, 
            // Steamworks automatically handles this by opening their default desktop web browser instead.
            SteamFriends.ActivateGameOverlayToWebPage(url);
        }
        public bool BeginUpload(WorkshopItem workShopItem, 
            OnUploadComplete onUploadComplete = null,
            object onUploadCompleteTag = null)
        {
            if (workshopUploadState == WorkshopUploadState.Uploading)
            {
                return false;
                //throw new Exception("Workshop upload is already in progress");
            }


            this._onUploadComplete = onUploadComplete;
            _onUploadCompleteTag = onUploadCompleteTag;

            if (isBugReport)
            {
                workShopItem.SetupAsBugReport();
                isBugReport = false;
            }
            
            if (Directory.Exists(workShopItem.folderPath.CompleteDirectory) == false)
            {
                throw new Exception($"Workshop item path does not exist: {workShopItem.folderPath.CompleteDirectory}");
            }

            this.workShopItem = workShopItem;
            
            ulong existingId = 0;

            // 1. Check if we have an existing ID
            string idPath = workShopItem.workshopIdPath().CompletePath(true);

            if (File.Exists(idPath))
            {
                string idText = File.ReadAllText(idPath).Trim();
                ulong.TryParse(idText, out existingId);
            }

            workshopUploadState = WorkshopUploadState.Uploading;

            if (existingId > 0)
            {
                // UPDATE EXISTING ITEM
                Console.WriteLine($"Updating existing Workshop item: {existingId}");
                PublishedFileId_t fileId = new PublishedFileId_t(existingId);

                updateHandle = SteamUGC.StartItemUpdate(applicationSettings.appId, fileId);
                setItemProperties(updateHandle);

                SteamAPICall_t submitHandle = SteamUGC.SubmitItemUpdate(updateHandle, "Updated map version.");
                _submitItemUpdateResult.Set(submitHandle);
            }
            else
            {
                // CREATE NEW ITEM
                Console.WriteLine("No ID found. Creating new Workshop item.");
                SteamAPICall_t handle = SteamUGC.CreateItem(applicationSettings.appId, EWorkshopFileType.k_EWorkshopFileTypeCommunity);
                _createItemResult.Set(handle);
            }

            return true;
        }

        private void OnItemCreated(CreateItemResult_t param, bool bIOFailure)
        {
            if (bIOFailure || param.m_eResult != EResult.k_EResultOK)
            {
                Console.WriteLine($"Failed to create item. Error: {param.m_eResult}");
                workshopUploadState = WorkshopUploadState.Failed;

                _onUploadComplete(false, _onUploadCompleteTag);
                return;
            }

            Console.WriteLine($"Item created with ID: {param.m_nPublishedFileId}");

            // Save the new ID to the map's source folder immediately
            ulong newId = param.m_nPublishedFileId.m_PublishedFileId;
            string idFilePath = workShopItem.workshopIdPath().CompletePath(true);
            File.WriteAllText(idFilePath, newId.ToString());

            Console.WriteLine($"Saved new Workshop ID {newId} to {idFilePath}");

            // 2. Start the update transaction using the newly generated ID
            updateHandle = SteamUGC.StartItemUpdate(applicationSettings.appId, param.m_nPublishedFileId);
            setItemProperties(updateHandle);

            // 3. Submit the transaction to begin the upload
            SteamAPICall_t submitHandle = SteamUGC.SubmitItemUpdate(updateHandle, $"Date: {DateTime.Now.ToString()}, Version: {HudLib.EngineVersionString}");
            _submitItemUpdateResult.Set(submitHandle);

            //_onUploadComplete(true, _onUploadCompleteTag);
        }

        private void setItemProperties(UGCUpdateHandle_t updateHandle)
        {
            // Set text metadata
            SteamUGC.SetItemTitle(updateHandle, workShopItem.title);
            SteamUGC.SetItemDescription(updateHandle, workShopItem.description);
            SteamUGC.SetItemVisibility(updateHandle, workShopItem.visibility);
            SteamUGC.SetItemContent(updateHandle, workShopItem.folderPath.CompleteDirectory);
            SteamUGC.SetItemTags(updateHandle, workShopItem.tags);
            // Optional: Add a preview image (must be under 1MB and an absolute file path)
            if (workShopItem.iconpath != null)
            {
                SteamUGC.SetItemPreview(updateHandle, workShopItem.iconpath.Value.CompletePath(true));
            }

            _isUploading = true;
        }

        private void OnItemSubmitted(SubmitItemUpdateResult_t param, bool bIOFailure)
        {
            _isUploading = false;
            updateHandle = UGCUpdateHandle_t.Invalid;

            if (bIOFailure || param.m_eResult != EResult.k_EResultOK)
            {
                Console.WriteLine($"Upload failed. Error: {param.m_eResult}");
                workshopUploadState = WorkshopUploadState.Failed;
                _onUploadComplete(false, _onUploadCompleteTag);
                return;
            }

            // The item is uploaded, but might be hidden if the legal agreement isn't signed
            if (param.m_bUserNeedsToAcceptWorkshopLegalAgreement)
            {
                Console.WriteLine("Item uploaded, but user must accept the Steam Workshop Legal Agreement.");
                // Optionally open the Steam overlay directly to the item page:
                // SteamFriends.ActivateGameOverlayToWebPage("steam://url/CommunityFilePage/" + param.m_nPublishedFileId);
            }
            else
            {
                Console.WriteLine("Workshop item uploaded successfully!");
                workshopUploadState = WorkshopUploadState.Completed;
                if (displayAfterUpload && param.m_nPublishedFileId.m_PublishedFileId != previusUpload.m_PublishedFileId)
                {
                    previusUpload = param.m_nPublishedFileId;
                    string url = $"https://steamcommunity.com/sharedfiles/filedetails/?id={param.m_nPublishedFileId}";
                    SteamFriends.ActivateGameOverlayToWebPage(url);
                }
            }
            _onUploadComplete?.Invoke(true, _onUploadCompleteTag);
        }

        public bool InWorkshopUploadProgress()
        {
            return _isUploading && updateHandle != UGCUpdateHandle_t.Invalid;
        }

        public void WorkshopUploadToHud(RichBoxContent content)
        {
            // 3. Only poll for progress while an upload is actually running
            if (InWorkshopUploadProgress())
            {
                content.h1("Steam workshop - upload", HudLib.TitleColor_Head);

                ulong bytesProcessed;
                ulong bytesTotal;

                EItemUpdateStatus status = SteamUGC.GetItemUpdateProgress(updateHandle, out bytesProcessed, out bytesTotal);

                // 4. Handle the various upload states to update your game UI
                switch (status)
                {
                    case EItemUpdateStatus.k_EItemUpdateStatusPreparingConfig:
                    case EItemUpdateStatus.k_EItemUpdateStatusPreparingContent:
                        //Console.WriteLine("Preparing files for upload...");
                        content.text(DssRef.todoLang.Workshop_PreparingFiles);
                        break;

                    case EItemUpdateStatus.k_EItemUpdateStatusUploadingContent:
                    case EItemUpdateStatus.k_EItemUpdateStatusUploadingPreviewFile:
                        if (bytesTotal > 0) // Prevent divide-by-zero
                        {
                            float progress = (float)bytesProcessed / bytesTotal * 100f;
                            //Console.WriteLine($"Uploading: {progress:0.0}% ({bytesProcessed}/{bytesTotal} bytes)");
                            content.text(string.Format(DssRef.todoLang.Workshop_UploadingProgress, TextLib.OneDecimal(progress), bytesProcessed, bytesTotal));
                        }
                        break;

                    case EItemUpdateStatus.k_EItemUpdateStatusCommittingChanges:
                        content.text("Upload finished. Awaiting Steam backend confirmation...");
                        break;
                }
            }

        }
        public void browseToHud(RichBoxContent content, string tag)
        {
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.SteamIcon, 0.8f), new RbSpace(),
                new RbText("Browse") }, new RbAction1Arg<string>(Ref.steam.OpenWorkshopFilteredByTag, tag),
                new RbTooltip_Text(DssRef.lang.Steam_OpenSteamOverlay), true));
        }
        public void optionsToHud(RichBoxContent content, bool bugReportOption)
        {
            if (isInitialized)
            {
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> {
                new RbImage(SpriteName.SteamIcon), new RbSpace(), new RbText("Display upload") },
                    DisplayAfterUploadProperty, null)
                { enabled = true });
                if (bugReportOption)
                {
                    content.newLine();
                    content.Add(new ArtCheckbox(new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.SteamIcon), new RbSpace(), new RbText("Send as bug report") },
                        BugReportProperty, null)
                    { enabled = true });
                }
            }
        }

        /// <summary>
        /// Queries the user's subscribed items, optionally filtering by required or excluded tags.
        /// Example: QuerySubscribedItems(onComplete, requiredTag: "Maps", excludedTag: "SaveFiles");
        /// </summary>
        public void QuerySubscribedItems(
            OnSubscribedItemsLoaded onComplete,
            string requiredTag = null,
            string excludedTag = null,
            uint page = 1)
        {
            _onSubscribedItemsLoaded = onComplete;
            //if (page == 1)
            //{
            //    _subscribedBuffer.Clear();
            //}

            UGCQueryHandle_t queryHandle = SteamUGC.CreateQueryUserUGCRequest(
                SteamUser.GetSteamID().GetAccountID(),
                EUserUGCList.k_EUserUGCList_Subscribed,
                EUGCMatchingUGCType.k_EUGCMatchingUGCType_Items_ReadyToUse,
                EUserUGCListSortOrder.k_EUserUGCListSortOrder_SubscriptionDateDesc,
                applicationSettings.appId,
                applicationSettings.appId,
                page
            );

            if (!string.IsNullOrEmpty(requiredTag))
            {
                SteamUGC.AddRequiredTag(queryHandle, requiredTag);
            }

            if (!string.IsNullOrEmpty(excludedTag))
            {
                SteamUGC.AddExcludedTag(queryHandle, excludedTag);
            }

            SteamAPICall_t apiCall = SteamUGC.SendQueryUGCRequest(queryHandle);
            _queryCompletedResult.Set(apiCall);
        }

        void OnSubscribedQueryCompleted(SteamUGCQueryCompleted_t param, bool bIOFailure)
        {
            if (bIOFailure || param.m_eResult != EResult.k_EResultOK)
            {
                Console.WriteLine($"Failed to query subscribed items: {param.m_eResult}");
                SteamUGC.ReleaseQueryUGCRequest(param.m_handle);
                _onSubscribedItemsLoaded?.Invoke(false, null, 0);
                return;
            }

            new Timer.Action1ArgTrigger<SteamUGCQueryCompleted_t>(async_OnSubscribedQueryCompleted, param);
        }

        void async_OnSubscribedQueryCompleted(SteamUGCQueryCompleted_t param)
        {
                //Debug.CrashIfMainThread();

            List<SubscribedWorkshopItem> _subscribedBuffer = new List<SubscribedWorkshopItem>((int)param.m_unNumResultsReturned);
            for (uint i = 0; i < param.m_unNumResultsReturned; i++)
            {
                if (SteamUGC.GetQueryUGCResult(param.m_handle, i, out SteamUGCDetails_t details))
                {
                    // Check local installation status
                    EItemState state = (EItemState)SteamUGC.GetItemState(details.m_nPublishedFileId);
                    bool installed = (state & EItemState.k_EItemStateInstalled) != 0;

                    string installFolder = null;
                    if (installed)
                    {
                        SteamUGC.GetItemInstallInfo(
                            details.m_nPublishedFileId,
                            out ulong sizeOnDisk,
                            out installFolder,
                            1024,
                            out uint timeStamp
                        );
                    }

                    // Optional: Read all tags attached to this item
                    uint tagCount = SteamUGC.GetQueryUGCNumTags(param.m_handle, i);
                    List<string> itemTags = new List<string>((int)tagCount);
                    for (uint t = 0; t < tagCount; t++)
                    {
                        if (SteamUGC.GetQueryUGCTag(param.m_handle, i, t, out string tagName, 256))
                        {
                            itemTags.Add(tagName);
                        }
                    }

                    _subscribedBuffer.Add(new SubscribedWorkshopItem
                    {
                        item = new WorkshopItem
                        {
                            title = details.m_rgchTitle,
                            description = details.m_rgchDescription,
                            folderPath = new FilePath(installFolder),
                            tags = itemTags
                        },
                        publishedFileId = details.m_nPublishedFileId,
                        isInstalled = installed,
                        
                    });
                }
            }

            // Always release the query handle to prevent memory leaks
            SteamUGC.ReleaseQueryUGCRequest(param.m_handle);

            const uint ResultsPerPage = 50;
            uint totalItems = param.m_unTotalMatchingResults;
            int totalPages = (int)((totalItems + ResultsPerPage - 1) / ResultsPerPage);

            _onSubscribedItemsLoaded?.Invoke(true, _subscribedBuffer, totalPages);
        }
    }
    public struct WorkshopItem
    {
        public const string BugReport_Tag = "Bug  report";
        /// <summary>
        /// tags will place items in a category
        /// </summary>
        public List<string> tags = new List<string>();
        public string title;
        public string description;

        /// <summary>
        /// Folder path to the content you want to upload. This should be an absolute path to a folder containing the files for your workshop item.
        /// </summary>
        public FilePath folderPath;

        /// <summary>
        /// Image file, max 1MB, to be used as the icon for the workshop item. This should be an absolute path to an image file. Can be inside or 
        /// </summary>
        public FilePath? iconpath;

        public ERemoteStoragePublishedFileVisibility visibility = ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic;

        public WorkshopItem()
        { 
        }

        public FilePath workshopIdPath()
        {
            FilePath path = folderPath;
            path.UseTimeMark = false;
            path.FileName = "workshop_id";
            path.FileEnd = ".txt";
            return path;
        }

        public void SetupAsBugReport()
        {
            title = "*BUG REPORT* " + title;
            description = "BUG REPORT FOR THE DEVELOPER: [please describe the issue]" + Environment.NewLine + description;
            tags.Add(BugReport_Tag);
        }
    }
    public struct SubscribedWorkshopItem
    {
        public PublishedFileId_t publishedFileId;
        public bool isInstalled;

        public WorkshopItem item;
    }
}
