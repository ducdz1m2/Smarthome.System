﻿using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Common;
using Smarthome.Domain.Enums;

namespace Smarthome.Domain.Entities.Inventory
{
    public class InventoryLog : BaseEntity
    {
        public int ChangeQuantity { get; set; } // Số lượng thay đổi (+ khi nhập, - khi bán)
        public InventoryChangeReason Reason { get; set; }
        public string? Note { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}
