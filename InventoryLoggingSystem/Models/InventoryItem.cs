using System;

namespace InventorySystem.Models
{
    // Immutable record representing an inventory item
    public record InventoryItem(
        int Id,
        string Name,
        int Quantity,
        DateTime DateAdded
    ) : IInventoryEntity;
}
