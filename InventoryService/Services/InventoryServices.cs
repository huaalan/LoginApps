using InventoryService.Models;
using System;
using System.Collections.Generic;

namespace InventoryService.Services
{
    public class InventoryServices: IInventoryServices
    {
        private readonly Dictionary<string, InventoryItems> _inventoryItems;

        public InventoryServices()
        {
            _inventoryItems = new Dictionary<string, InventoryItems>();
        }

        public InventoryItems AddInventoryItems(InventoryItems items)
        {
            if (!_inventoryItems.ContainsKey(items.ItemName))
            {
                _inventoryItems.Add(items.ItemName, items);
            }

            return _inventoryItems[items.ItemName];
        }

        public Dictionary<string, InventoryItems> GetInventoryItems()
        {
            return _inventoryItems;
        }
    }
}
