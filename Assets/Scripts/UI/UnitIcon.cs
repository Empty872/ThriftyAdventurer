using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace.UI
{
    public class UnitIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private GroupSlotDrawer _groupSlotDrawer;
        [SerializeField] private Image _selectedIndicator;
        [SerializeField] private Image _image;
        [SerializeField] private Image _healthBar;
        // private Vector3 _startPosition;
        public GroupSlotDrawer GroupSlotDrawer => _groupSlotDrawer;

        public PlayerUnit Unit { get; private set; }

        // private void Start()
        // {
        //     StartCoroutine(SetStartPosition());
        //     // _image.enabled = false;
        // }

        // private IEnumerator SetStartPosition()
        // {
        //     yield return null;
        //     _startPosition = transform.position;
        // }


        public void Visualize(PlayerUnit unit)
        {
            if (Unit is not null)
            {
                Unit.Characteristics.OnHealthChanged -= OnHealthChanged;
            }

            Unit = unit;
            _image.enabled = unit is not null;
            _healthBar.enabled = unit is not null;
            if (unit is not null)
            {
                _image.sprite = unit.Icon;
                _healthBar.fillAmount = unit.Characteristics.Health / unit.Characteristics.MaxHealth;
                unit.Characteristics.OnHealthChanged += OnHealthChanged;
            }
        }

        private void OnHealthChanged(float health, float maxHealth)
        {
            _healthBar.fillAmount = health / maxHealth;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_image.enabled || !GameController.Instance.IsCompletedStage)
            {
                return;
            }

            transform.SetParent(transform.root);
            transform.SetAsLastSibling();
            _image.raycastTarget = false;
            _selectedIndicator.raycastTarget = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_image.enabled || !GameController.Instance.IsCompletedStage)
            {
                return;
            }

            transform.position = MouseController.Instance.MousePosition;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_image.enabled || !GameController.Instance.IsCompletedStage)
            {
                return;
            }

            ResetIcon();
        }

        public void ResetIcon()
        {
            transform.position = _groupSlotDrawer.transform.position;
            transform.SetParent(_groupSlotDrawer.transform);
            _image.raycastTarget = true;
            _selectedIndicator.raycastTarget = true;
        }
    }
}