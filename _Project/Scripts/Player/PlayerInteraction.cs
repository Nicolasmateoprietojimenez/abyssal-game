using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private float interactDistance = 2.5f;
    [SerializeField] private string outlineLayer = "Outline";

    private Camera _camera;
    private GameObject _currentHighlighted;
    private int _outlineLayerIndex;
    private int _defaultLayerIndex;

    private void Start()
    {
        _camera = Camera.main;
        _outlineLayerIndex = LayerMask.NameToLayer(outlineLayer);
        _defaultLayerIndex = LayerMask.NameToLayer("Default");
    }

    private void Update()
    {
        if (_camera == null) return;

        Ray ray = _camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            ItemPickup pickup = hit.collider.GetComponent<ItemPickup>();

            if (pickup != null)
            {
                // Resaltar nuevo objeto
                if (_currentHighlighted != pickup.gameObject)
                {
                    RemoveHighlight();
                    _currentHighlighted = pickup.gameObject;
                    SetLayer(_currentHighlighted, _outlineLayerIndex);
                }
                return;
            }
        }

        // Si no hay objeto enfrente, quitar highlight
        RemoveHighlight();
    }

    private void RemoveHighlight()
    {
        if (_currentHighlighted != null)
        {
            SetLayer(_currentHighlighted, _defaultLayerIndex);
            _currentHighlighted = null;
        }
    }

    private void SetLayer(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            child.gameObject.layer = layer;
    }
}