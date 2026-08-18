using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private List<TextMeshProUGUI> _buttonText;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color _hoverColor = Color.red;

    [SerializeField] private List<Image> _hoverSprite;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_buttonText != null)
            foreach (var text in _buttonText)
                text.color = _hoverColor;

        if (_hoverSprite != null)
            foreach(var obj in _hoverSprite)
                obj.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {

        if (_buttonText != null)
            foreach (var text in _buttonText)
                text.color = normalColor;

        if (_hoverSprite != null)
            foreach(var obj in _hoverSprite)
                obj.gameObject.SetActive(false);
    }
}
