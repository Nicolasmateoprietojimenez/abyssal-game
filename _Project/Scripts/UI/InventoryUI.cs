using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("Item Bar")]
    [SerializeField] private GameObject itemBar;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private GameObject itemSlotPrefab;
    [SerializeField] private float hideDelay = 3f;

    [Header("Carousel")]
    [SerializeField] private float slotSpacing = 130f;
    [SerializeField] private float animationSpeed = 10f;
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 0.85f;

    [Header("Interact")]
    [SerializeField] private TextMeshProUGUI interactText;

    private PlayerInventory playerInventory;
    private List<GameObject> _slots = new List<GameObject>();
    private int _selectedIndex = 0;
    private float _currentOffset = 0f;
    private float _targetOffset = 0f;
    private float _hideTimer;
    private bool _isVisible;

    private void Start()
    {
        itemBar.SetActive(false);
    }

    private void Update()
    {
        // Buscar inventario del jugador local
        if (playerInventory == null)
        {
            foreach (var inv in FindObjectsByType<PlayerInventory>())
            {
                if (inv.IsOwner)
                {
                    playerInventory = inv;
                    playerInventory.OnInventoryChanged += RebuildSlots;
                    break;
                }
            }
            return;
        }

        // Scroll
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            _hideTimer = hideDelay;
            if (!_isVisible) ShowBar();

            int count = playerInventory.items.Count;
            if (count > 0)
            {
                if (scroll > 0) _selectedIndex--;
                else _selectedIndex++;
                _selectedIndex = Mathf.Clamp(_selectedIndex, 0, count - 1);
                _targetOffset = -_selectedIndex * slotSpacing;
            }
        }

        // Auto ocultar
        if (_isVisible)
        {
            _hideTimer -= Time.deltaTime;
            if (_hideTimer <= 0f) HideBar();
        }

        // Animar carousel
        if (_isVisible) AnimateSlots();

        UpdateInteractText();
    }

    private void ShowBar()
    {
        itemBar.SetActive(true);
        _isVisible = true;
        RebuildSlots();
    }

    private void HideBar()
    {
        itemBar.SetActive(false);
        _isVisible = false;
    }

    private void RebuildSlots()
    {
        // Limpiar
        foreach (var slot in _slots)
            if (slot != null) Destroy(slot);
        _slots.Clear();

        if (playerInventory == null) return;

        var items = playerInventory.HasTwoHandedItem
            ? new List<ItemData> { playerInventory.twoHandedItem }
            : playerInventory.items;

        for (int i = 0; i < items.Count; i++)
        {
            GameObject slot = Instantiate(itemSlotPrefab, slotContainer);
            slot.name = $"Slot_{i}";

            // Posicion inicial
            RectTransform rt = slot.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(i * slotSpacing + _currentOffset, 0);

            // Icono
            var icon = slot.transform.Find("ItemIcon")?.GetComponent<UnityEngine.UI.Image>();
            if (icon != null && items[i].icon != null)
                icon.sprite = items[i].icon;

            // Texto
            var label = slot.transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            if (label != null)
                label.text = items[i].itemName;

            var info = slot.transform.Find("ItemInfo")?.GetComponent<TextMeshProUGUI>();
            if (info != null)
                info.text = $"{items[i].weight}kg · ${items[i].basePrice}";

            var infoInit = slot.transform.Find("ItemInfo")?.GetComponent<TextMeshProUGUI>();
            if (infoInit != null) infoInit.gameObject.SetActive(false);

            // Ocultar texto al crear
            var labelInit = slot.transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            if (labelInit != null) labelInit.gameObject.SetActive(false);
            _slots.Add(slot);
        }
    }

    private void AnimateSlots()
    {
        _currentOffset = Mathf.Lerp(_currentOffset, _targetOffset, Time.deltaTime * animationSpeed);

        for (int i = 0; i < _slots.Count; i++)
        {
            if (_slots[i] == null) continue;

            RectTransform rt = _slots[i].GetComponent<RectTransform>();

            float xPos = i * slotSpacing + _currentOffset;
            rt.anchoredPosition = new Vector2(xPos, 0);

            float scale = (i == _selectedIndex) ? selectedScale : normalScale;
            rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one * scale, Time.deltaTime * animationSpeed);

            // Texto solo en seleccionado
            var label = _slots[i].transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            if (label != null)
                label.gameObject.SetActive(i == _selectedIndex);
            var info = _slots[i].transform.Find("ItemInfo")?.GetComponent<TextMeshProUGUI>();
            if (info != null)
                info.gameObject.SetActive(i == _selectedIndex);

            // Color de fondo
            var bg = _slots[i].GetComponent<UnityEngine.UI.Image>();
            if (bg != null)
            {
                Color target = (i == _selectedIndex)
                    ? new Color(0.1f, 0.3f, 0.8f, 0.9f)
                    : new Color(0.1f, 0.1f, 0.1f, 0.7f);
                bg.color = Color.Lerp(bg.color, target, Time.deltaTime * animationSpeed);
            }
        }
    }
    private void UpdateInteractText()
    {
        Camera cam = Camera.main;
        if (cam == null) { interactText.gameObject.SetActive(false); return; }

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        if (Physics.Raycast(ray, out RaycastHit hit, 2.5f))
        {
            ItemPickup pickup = hit.collider.GetComponent<ItemPickup>();
            if (pickup != null)
            {
                interactText.text = $"[E] Recoger {pickup.itemData.itemName}";
                interactText.gameObject.SetActive(true);
                return;
            }
        }
        interactText.gameObject.SetActive(false);
    }
}