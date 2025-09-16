using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Transaction : BaseEntity
{
    // public string TransactionId { get; set; }

    public string? WalletId { get; set; }

    public string? Type { get; set; }

    public decimal? Amount { get; set; }

    public string? Status { get; set; }

    public virtual Wallet? Wallet { get; set; }
}
