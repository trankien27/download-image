using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Download_Image_Event.Models
{
        public class TransactionResponse
        {
            public string Message { get; set; }
            public TransactionData Data { get; set; }
            public DateTime CurrentTime { get; set; }
        }

        public class TransactionData
        {
            public decimal TotalRevenue { get; set; }
            public decimal TotalDiscount { get; set; }
            public decimal TotalRefundAmount { get; set; }
            public int TotalPrintNumber { get; set; }
            public int TotalItems { get; set; }
            public int TotalPages { get; set; }

            public List<Transaction> Items { get; set; }
        }

        public class Transaction
        {
            public Guid Id { get; set; }
            public DateTime RecordAt { get; set; }
            public string Code { get; set; }

            public int? SubscriberId { get; set; }
            public int? StoreId { get; set; }
            public int? BoothId { get; set; }
            public int? LayoutId { get; set; }
            public int? ThemeId { get; set; }
            public int? ThemeVideoId { get; set; }
            public int? VoucherId { get; set; }
            public int? FilterId { get; set; }

            public int? PrintNumber { get; set; }
            public decimal? LayoutAmount { get; set; }
            public decimal? PrintAmount { get; set; }
            public decimal? Discount { get; set; }
            public decimal? Deposit { get; set; }

            public int? CaptureMode { get; set; }
            public int? Type { get; set; }

            public int? PurchaseDuration { get; set; }
            public int? CaptureDuration { get; set; }
            public int? EditDuration { get; set; }

            public decimal? RefundAmount { get; set; }
            public string? RefundReason { get; set; }

            public string? StoreName { get; set; }
            public string? BoothName { get; set; }
            public string? LayoutName { get; set; }
            public string? ThemeName { get; set; }
            public string? ThemeUrl { get; set; }
            public string? ThemeVideoName { get; set; }
            public string? VoucherName { get; set; }
            public string? FilterName { get; set; }
            public string? SubscriberName { get; set; }
            public string? OrderCode { get; set; }

            public int? ExtraPrintNumber { get; set; }
            public int? PaymentMethod { get; set; }
            public string? UserName { get; set; }

            public List<StaticResource>? StaticResources { get; set; }
            public List<object>? Stickers { get; set; }
            public List<object>? CapturePositions { get; set; }
        }
    public class TransactionDetail
    {
        public Guid? Id { get; set; }
        public DateTime? RecordAt { get; set; }
        public string? Code { get; set; }
        public int? SubscriberId { get; set; }
        public int? StoreId { get; set; }
        public int? BoothId { get; set; }
        public int? LayoutId { get; set; }
        public int? ThemeId { get; set; }
        public int? ThemeVideoId { get; set; }
        public int? VoucherId { get; set; }
        public int? FilterId { get; set; }
        public int? PrintNumber { get; set; }
        public decimal? LayoutAmount { get; set; }
        public decimal? PrintAmount { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Deposit { get; set; }
        public int? CaptureMode { get; set; }
        public int? Type { get; set; }
        public int? PurchaseDuration { get; set; }
        public int? CaptureDuration { get; set; }
        public int? EditDuration { get; set; }
        public decimal? RefundAmount { get; set; }
        public string? RefundReason { get; set; }
        public string? StoreName { get; set; }
        public string? BoothName { get; set; }
        public string? LayoutName { get; set; }
        public string? ThemeName { get; set; }
        public string? ThemeUrl { get; set; }
        public string? ThemeVideoName { get; set; }
        public string? VoucherName { get; set; }

        public List<StaticResource>? StaticResources { get; set; }
    }
    public class TransactionDetailResponse
    {
        public string Message { get; set; }
        public TransactionDetail Data { get; set; }
    }
    public class StaticResource
    {
        public string ContentType { get; set; }
        public string Url { get; set; }
    }

}

