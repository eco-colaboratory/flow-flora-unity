using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Application.Managers;

namespace EcoGame.Inventory.Presentation.Views
{
    /// <summary>
    /// UI Toolkit Controller for the Inventory screen.
    /// Handles visual element querying and direct UI interactions.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class InventoryView : MonoBehaviour
    {
        public event Action OnCloseClicked;
        public event Action<string> OnItemSelected;
        public event Action<string> OnUseClicked;

        private VisualElement _root;
        private ScrollView _itemGrid;
        private Label _itemNameLabel;
        private Label _itemDescriptionLabel;
        private VisualElement _itemPreview;
        private Button _useButton;
        private Button _closeButton;

        // Tabs
        private Button _tabAll;
        private Button _tabSeed;
        private Button _tabConsumable;
        private Button _tabDecor;

        private string _selectedItemId;
        private ItemCategory? _currentFilter = null; // null means 'All'

        // Cache for filtering
        private List<InventoryItem> _cachedItems = new List<InventoryItem>();
        private Func<string, ItemDefinition> _getMetadataCache;

        private void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;

            // Query elements
            _itemGrid = _root.Q<ScrollView>("item-grid");
            _itemNameLabel = _root.Q<Label>("item-name");
            _itemDescriptionLabel = _root.Q<Label>("item-description");
            _itemPreview = _root.Q<VisualElement>("item-preview");
            _useButton = _root.Q<Button>("use-button");
            _closeButton = _root.Q<Button>("close-button");

            _tabAll = _root.Q<Button>("tab-all");
            _tabSeed = _root.Q<Button>("tab-seed");
            _tabConsumable = _root.Q<Button>("tab-consumable");
            _tabDecor = _root.Q<Button>("tab-decor");

            // Bind events
            _closeButton.clicked += () => OnCloseClicked?.Invoke();
            _useButton.clicked += () => {
                if (!string.IsNullOrEmpty(_selectedItemId))
                    OnUseClicked?.Invoke(_selectedItemId);
            };

            // Bind tab events
            _tabAll?.RegisterCallback<ClickEvent>(evt => SelectTab(null, _tabAll));
            _tabSeed?.RegisterCallback<ClickEvent>(evt => SelectTab(ItemCategory.Seed, _tabSeed));
            _tabConsumable?.RegisterCallback<ClickEvent>(evt => SelectTab(ItemCategory.Consumable, _tabConsumable));
            _tabDecor?.RegisterCallback<ClickEvent>(evt => SelectTab(ItemCategory.Decor, _tabDecor));
        }

        private void SelectTab(ItemCategory? category, Button selectedTab)
        {
            _currentFilter = category;

            // Update UI class
            _tabAll?.RemoveFromClassList("tab-active");
            _tabSeed?.RemoveFromClassList("tab-active");
            _tabConsumable?.RemoveFromClassList("tab-active");
            _tabDecor?.RemoveFromClassList("tab-active");
            selectedTab?.AddToClassList("tab-active");

            // Re-render
            ApplyFilterAndRender();
        }

        public void SetVisible(bool visible)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>
        /// Populates the grid with items.
        /// </summary>
        public void RenderInventory(List<InventoryItem> items, Func<string, ItemDefinition> getMetadata)
        {
            _cachedItems = items;
            _getMetadataCache = getMetadata;
            ApplyFilterAndRender();
        }

        private void ApplyFilterAndRender()
        {
            _itemGrid.Clear();
            if (_cachedItems == null || _getMetadataCache == null) return;

            foreach (var item in _cachedItems)
            {
                var metadata = _getMetadataCache(item.ItemId);
                
                // If filter is active and doesn't match the category, skip
                if (metadata != null && _currentFilter.HasValue && metadata.Category != _currentFilter.Value)
                {
                    continue;
                }

                var slot = CreateItemSlot(item, metadata);
                _itemGrid.Add(slot);
            }
        }

        private VisualElement CreateItemSlot(InventoryItem item, ItemDefinition metadata)
        {
            var slot = new VisualElement();
            slot.AddToClassList("item-slot");
            
            if (item.ItemId == _selectedItemId)
                slot.AddToClassList("item-slot--selected");

            var icon = new VisualElement();
            icon.AddToClassList("slot-icon");
            
            // Look up the full ItemData from the Manager to get the Sprite
            if (InventoryManager.Instance != null)
            {
                var fullData = InventoryManager.Instance.GetItemData(item.ItemId);
                if (fullData != null && fullData.Icon != null)
                {
                    icon.style.backgroundImage = new StyleBackground(fullData.Icon);
                }
            }

            slot.Add(icon);

            var qty = new Label(item.Quantity.ToString());
            qty.AddToClassList("slot-quantity");
            slot.Add(qty);

            slot.RegisterCallback<ClickEvent>(evt => {
                SelectSlot(slot, item.ItemId);
                OnItemSelected?.Invoke(item.ItemId);
            });

            return slot;
        }

        private void SelectSlot(VisualElement slot, string itemId)
        {
            _selectedItemId = itemId;
            
            // Unselect others
            _itemGrid.Query(className: "item-slot").ForEach(s => s.RemoveFromClassList("item-slot--selected"));
            slot.AddToClassList("item-slot--selected");
        }

        public void UpdateDetails(ItemDefinition metadata)
        {
            if (metadata == null)
            {
                _itemNameLabel.text = "Unknown Item";
                _itemDescriptionLabel.text = "No data found for this item.";
                return;
            }

            _itemNameLabel.text = metadata.Name;
            _itemDescriptionLabel.text = metadata.Description;
            _useButton.SetEnabled(metadata.IsConsumable);

            // Update preview icon
            if (InventoryManager.Instance != null && _itemPreview != null)
            {
                var fullData = InventoryManager.Instance.GetItemData(metadata.Id);
                if (fullData != null && fullData.Icon != null)
                {
                    _itemPreview.style.backgroundImage = new StyleBackground(fullData.Icon);
                }
                else
                {
                    _itemPreview.style.backgroundImage = null;
                }
            }
        }
    }
}
