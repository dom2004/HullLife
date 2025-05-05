using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterLoader : MonoBehaviour
{
    [SerializeField] private Sprite[] outfits;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        int index = PlayerPrefs.GetInt("SelectedOutfitIndex", 0);
        sr.sprite = outfits[index];
    }
}
