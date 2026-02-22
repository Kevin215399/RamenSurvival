using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Pot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer broth;
    [SerializeField] private SpriteRenderer noodles;
    [SerializeField] private SpriteRenderer egg;
    [SerializeField] private GameObject onion;
    [SerializeField] private GameObject pepper;
    [SerializeField] private SpriteRenderer seaweed;

    [SerializeField] private Slider slider;
    private float cookTime = 0;

    private bool hasOnions = false;
    private bool hasPepper = false;
    private bool hasEgg = false;
    private bool hasSeaweed = false;
    private bool hasNoodles = false;

    private void Start()
    {
        broth.enabled = true;
        broth.color = new Color(1, 1, 1, 0);

        egg.enabled = false;
        onion.SetActive(false);
        pepper.SetActive(false);
        seaweed.enabled = false;
    }
    private void Update()
    {
        cookTime += Time.deltaTime;

        if (hasOnions || hasPepper || hasNoodles)
        {
            broth.color = new Color(1, 1, 1, broth.color.a + Time.deltaTime / 5);
        }
    }
    public void AddIngredient(int ingredient)
    {
        switch (ingredient)
        {
            case 0:
                hasNoodles = true;
                break;
            case 1:
                hasEgg = true;
                break;
            case 2:
                hasOnions = true;
                break;
            case 3:
                hasPepper = true;
                break;
            case 4:
                hasSeaweed = true;
                break;
        }
    }

}
