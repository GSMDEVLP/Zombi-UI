using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetImage : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private List<Sprite> _sprites;

    private int _spriteIndex;
    private void Awake()
    {
        _spriteIndex = Random.Range(0, _sprites.Count);
        _image.sprite = _sprites[_spriteIndex];
    }
}
