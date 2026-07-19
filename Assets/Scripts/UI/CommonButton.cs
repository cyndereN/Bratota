using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CommonButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    private TextMeshProUGUI text;
    private Color originalImageColor;
    private Color originalTextColor;

    private void Awake()
    {
        image = GetComponent<Image>();
        text = GetComponentInChildren<TextMeshProUGUI>();
        originalImageColor = image.color;
        originalTextColor = text.color;
    }

    
    public void OnPointerEnter(PointerEventData eventData)
    {
        image.color = Color.white;
        text.color = Color.black;
        
        if (GameManager.Instance.menuMusic != null)
        {
            GameObject musicObj = Instantiate(GameManager.Instance.menuMusic);
            AudioSource audioSource = musicObj.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                Destroy(musicObj, audioSource.clip.length);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.color = Color.black;
        text.color = Color.white;
    }
}
