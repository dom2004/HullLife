using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCustomiser : MonoBehaviour
{
    [SerializeField] private UITrigger uiTrigger;
    [SerializeField] private SpriteRenderer characterSprite;
    [SerializeField] private Sprite[] outfits;
    public UnityEngine.UI.Image uiPreviewImage;
    private int currentIndex = 0;


    public void NextOutfit()
    {
        currentIndex = (currentIndex + 1) % outfits.Length;
        characterSprite.sprite = outfits[currentIndex];
        ApplyOutfitPreview();
        Debug.Log("Next outfit.");
    }

    public void PreviousOutfit()
    {
        currentIndex = (currentIndex - 1 + outfits.Length) % outfits.Length;
        characterSprite.sprite = outfits[currentIndex];
        ApplyOutfitPreview();
        Debug.Log("Previous outfit.");
    }

    public void ApplyOutfit()
    {
        characterSprite.sprite = outfits[currentIndex];
        uiPreviewImage.sprite = outfits[currentIndex];

        PlayerPrefs.SetInt("SelectedOutfitIndex", currentIndex);
        PlayerPrefs.Save();
        Debug.Log("Outfit applied: " + currentIndex);

        if (uiTrigger != null)
        {
            uiTrigger.CloseMenu();
        }
    }

    private void ApplyOutfitPreview()
    {
        if (uiPreviewImage != null)
        {
            uiPreviewImage.sprite = outfits[currentIndex];
        }
    }
}
