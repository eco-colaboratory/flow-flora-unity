using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Application.Managers;
using EcoGame.Inventory.Infrastructure.Data;

namespace EcoGame.Inventory.Presentation.Views
{
    /// <summary>
    /// UI Toolkit controller for the Inventory screen.
    /// Renders the UserInventory and emits selection / use events keyed by InventoryItem.Id.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class InventoryView : MonoBehaviour
    {
        public event Action OnCloseClicked;
        public event Action<string> OnItemSelected;  // inventoryItemId
        public event Action<string> OnUseClicked;    // inventoryItemId

        private VisualElement _root;
        private ScrollView _itemGrid;
        private Label _itemNameLabel;
        private Label _itemDescriptionLabel;
        private VisualElement _itemPreview;
        private Button _useButton;
        private Button _closeButton;

        private Button _tabAll;
        private Button _tabSeed;
        private Button _tabConsumable;
        private Button _tabDecor;

        private string _selectedInventoryItemId;
        private ItemCategory? _currentFilter;

        private UserInventory _cachedInventory;

        private void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;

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

            if (_closeButton != null) _closeButton.clicked += () => OnCloseClicked?.Invoke();
            if (_useButton != null)
                _useButton.clicked += () =>
                {
                    if (!string.IsNullOrEmpty(_selectedInventoryItemId))
                        OnUseClicked?.Invoke(_selectedInventoryItemId);
                };

            _tabAll?.RegisterCallback<ClickEvent>(_ => SelectTab(null, _tabAll));
            _tabSeed?.RegisterCallback<ClickEvent>(_ => SelectTab(ItemCategory.Seed, _tabSeed));
            _tabConsumable?.RegisterCallback<ClickEvent>(_ => SelectTab(ItemCategory.Consumable, _tabConsumable));
            _tabDecor?.RegisterCallback<ClickEvent>(_ => SelectTab(ItemCategory.Decor, _tabDecor));
            // HarvestProduct items intentionally not tabbed — visible in All only (MVP).
        }

        private void SelectTab(ItemCategory? category, Button selectedTab)
        {
            _currentFilter = category;

            _tabAll?.RemoveFromClassList("tab-active");
            _tabSeed?.RemoveFromClassList("tab-active");
            _tabConsumable?.RemoveFromClassList("tab-active");
            _tabDecor?.RemoveFromClassList("tab-active");
            selectedTab?.AddToClassList("tab-active");

            ApplyFilterAndRender();
        }

        public void SetVisible(bool visible)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void RenderInventory(UserInventory inventory)
        {
            _cachedInventory = inventory;
            ApplyFilterAndRender();
        }

        private void ApplyFilterAndRender()
        {
            _itemGrid.Clear();
            if (_cachedInventory == null || _cachedInventory.Items == null) return;

            foreach (var entry in _cachedInventory.Items)
            {
                if (_currentFilter.HasValue && entry.Category != _currentFilter.Value) continue;
                _itemGrid.Add(CreateItemSlot(entry));
            }
        }

        private VisualElement CreateItemSlot(InventoryItem entry)
        {
            var slot = new VisualElement();
            slot.AddToClassList("item-slot");

            if (entry.Id == _selectedInventoryItemId)
                slot.AddToClassList("item-slot--selected");

            var icon = new VisualElement();
            icon.AddToClassList("slot-icon");

            ItemDataSO data = null;
            if (InventoryManager.Instance != null)
            {
                data = InventoryManager.Instance.GetItemData(entry.GetReferenceId());
                if (data != null && data.Icon != null)
                    icon.style.backgroundImage = new StyleBackground(data.Icon);
            }

            slot.Add(icon);

            var qty = new Label(entry.Quantity.ToString());
            qty.AddToClassList("slot-quantity");
            slot.Add(qty);

            slot.RegisterCallback<ClickEvent>(_ =>
            {
                SelectSlot(slot, entry.Id);
                OnItemSelected?.Invoke(entry.Id);
            });

            return slot;
        }

        private void SelectSlot(VisualElement slot, string inventoryItemId)
        {
            _selectedInventoryItemId = inventoryItemId;
            _itemGrid.Query(className: "item-slot").ForEach(s => s.RemoveFromClassList("item-slot--selected"));
            slot.AddToClassList("item-slot--selected");
        }

        public void UpdateDetails(ItemDataSO data)
        {
            if (data == null)
            {
                _itemNameLabel.text = "Unknown Item";
                _itemDescriptionLabel.text = "No data found for this item.";
                _useButton?.SetEnabled(false);
                if (_itemPreview != null) _itemPreview.style.backgroundImage = null;
                return;
            }

            _itemNameLabel.text = data.DisplayName;
            _itemDescriptionLabel.text = data.Description;
            // Both seeds (equip) and consumables (consume) use the Use button.
            // HarvestProduct: Use disabled by design — no consumption use case at MVP.
            _useButton?.SetEnabled(data.IsSeed || data.IsConsumable);

            if (_itemPreview != null)
                _itemPreview.style.backgroundImage = data.Icon != null ? new StyleBackground(data.Icon) : null;
        }
    }
}
