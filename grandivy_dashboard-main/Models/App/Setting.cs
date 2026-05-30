using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grandivydashboard.Models.App
{
    [Table("Settings", Schema = "public")]
    public partial class Setting
    {
        [Required]
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Logo { get; set; }

        public string Banner { get; set; }
        public string BannerTwo { get; set; }
        public string BannerText { get; set; }

        public string ContactUsLink { get; set; }

        [Column("TRCWalletAddress")]
        public string TRCWalletAddress { get; set; }

        [Column("TRCQrCode")]
        public string TRCQrCode { get; set; }

        [Column("ERCQrCode")]
        public string ERCQrCode { get; set; }

        [Column("ERCWalletAddress")]
        public string ERCWalletAddress { get; set; }
    }
}