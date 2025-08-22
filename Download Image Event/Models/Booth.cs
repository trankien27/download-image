using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Download_Image_Event.Models
{
    public class BoothResponse
    {
        public string Message { get; set; }
        public BoothData Data { get; set; }
        public DateTime? CurrentTime { get; set; } // có API trả về, có API không -> nullable
    }

    public class BoothData
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public List<Booth> Items { get; set; }
    }

    public class Booth
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string? Name { get; set; }
        public int? Type { get; set; }
        public int? StoreId { get; set; }
        public int? SubscriberId { get; set; }
        public int? LayoutListId { get; set; }
        public int? FilterListId { get; set; }
        public int? ThemeListId { get; set; }
        public int? ThemeVideoListId { get; set; }
        public int? StickerListId { get; set; }
        public int? BackgroundListId { get; set; }
        public int? CapturePositionListId { get; set; }
        public int? UiTemplateId { get; set; }
        public string? Reason { get; set; }
        public bool? IsSticker { get; set; }
        public bool? IsRotatePhoto { get; set; }
        public bool? IsDigitalBackground { get; set; }
        public bool? IsPay { get; set; }
        public bool? IsActive { get; set; }
        public int? OrderNo { get; set; }
        public string? StoreName { get; set; }
        public string? SubscriberName { get; set; }
        public string? LayoutListName { get; set; }
        public string? ThemeListName { get; set; }
        public string? ThemeVideoListName { get; set; }
        public string? StickerListName { get; set; }
        public string? BackgroundListName { get; set; }
        public string? CapturePositionListName { get; set; }
        public string? UiTemplateName { get; set; }
        public string? SyncVersion { get; set; }
        public string? WebAppVersion { get; set; }
        public string? PortBillAcceptor { get; set; }
        public bool? IsUseBillAcceptor { get; set; }
        public string? BillAcceptorType { get; set; }
        public bool? IsUseQRBox { get; set; }
        public string? PortQRBox { get; set; }
        public string? FilterListName { get; set; }
        public bool? IsUsePayMomoQR { get; set; }
        public bool? IsTakePhotoOrigin { get; set; }
        public bool? IsMultipleCamera { get; set; }  // có nơi null
        public bool? IsLayout620 { get; set; }
        public int? TimeCountDown { get; set; }
        public int? DelayTimeCountDown { get; set; }
        public int? TimeLimit { get; set; }          // có nơi null
        public int? TestsNumber { get; set; }        // có nơi null
        public bool? IsPrintCard { get; set; }
        public bool? IsPrintingBooth { get; set; }
        public List<ChatBotInfo>? ChatBots { get; set; } = new();
        public int? ChatBotType { get; set; }
        public int? NumberOfPrintRemain { get; set; }
        public bool? IsTestFrame { get; set; }       // có nơi null
        public string? FromTime { get; set; }         // "HH:mm:ss" hoặc ""
        public string? ToTime { get; set; }           // "HH:mm:ss" hoặc ""
        public int? NumberOfUses { get; set; }       // có nơi null
        public int? AlbumId { get; set; }
        public string? AlbumName { get; set; }
    }

    public class ChatBotInfo
    {
        public int Id { get; set; }
        public int BoothId { get; set; }
        public int ChatBotType { get; set; }
        public string ChatBotId { get; set; }
        public string ChatBotMomoId { get; set; }
    }

}
