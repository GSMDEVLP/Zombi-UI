using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SetText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private List<string> _texts;

    private int _textIndex;
    private void Awake()
    {
        _textIndex = Random.Range(0, _texts.Count);
        _text.text = _texts[_textIndex];
    }

}
