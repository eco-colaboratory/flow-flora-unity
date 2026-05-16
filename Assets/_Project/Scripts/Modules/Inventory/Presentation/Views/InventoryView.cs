using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using EcoGame.Inventory.Domain.Entities;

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

        private string _selectedItemId;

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

            // Bind events
            _closeButton.clicked += () => OnCloseClicked?.Invoke();
            _useButton.clicked += () => {
                if (!string.IsNullOrEmpty(_selectedItemId))
                    OnUseClicked?.Invoke(_selectedItemId);
            };

            // Hide by default if needed, or controlled by Presenter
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
            _itemGrid.Clear();

            foreach (var item in items)
            {
                var metadata = getMetadata(item.ItemId);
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
            // Set background image from metadata.IconKey (simplified for now)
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
        }
    }
}
