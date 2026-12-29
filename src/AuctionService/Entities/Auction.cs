using System.ComponentModel.DataAnnotations;
using AuctionService.Enums;

namespace AuctionService.Entities;

public class Auction
{
    [MaxLength(39)]
    public string Id { get; set; } = Guid.CreateVersion7().ToString();
    public int ReservePrice { get; set; } = 0;
    [MaxLength(100)]
    public required string Seller { get; set; }
    [MaxLength(100)]
    public string? Winner { get; set; }
    public int? SoldAmount { get; set; }
    public int? CurrentHighBid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime AuctionEnd { get; set; }
    public Status Status { get; set; }
    public required Item Item { get; set; }
}