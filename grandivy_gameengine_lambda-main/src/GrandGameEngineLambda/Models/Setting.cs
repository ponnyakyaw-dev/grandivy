using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GrandGameEngineLambda.Models;

public  class Setting:BaseModel
{
    public string? Title { get; set; }

    public string? Logo { get; set; }

    public string? Banner { get; set; }

    public string? BannerTwo { get; set; }

    public string? BannerText { get; set; }

    public string? ContactUsLink { get; set; }

    [Column("TRCWalletAddress")]
    public string? TrcwalletAddress { get; set; }

    [Column("TRCQrCode")]
    public string? TrcqrCode { get; set; }

    [Column("ERCQrCode")]
    public string? ErcqrCode { get; set; }

    [Column("ERCWalletAddress")]
    public string? ErcwalletAddress { get; set; }
}
