using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Wallet : BaseEntity
{
    // public string WalletId { get; set; }

    public string? UserId { get; set; }

    public decimal? Balance { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User? User { get; set; }
}
