using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourcePopulator : MonoBehaviour
{
    [SerializeField] private GameObject stick;
    [SerializeField] private GameObject stone;
    [SerializeField] private GameObject grass;
    [SerializeField] private float domainMin = -20;
    [SerializeField] private float domainMax = 20;
    [SerializeField] private float rangeMin = -20;
    [SerializeField] private float rangeMax = 20;
    private void Start()
    {
        for (int i = 0; i < 80; i++)
        {
            GameObject x = Instantiate(stick);
            x.transform.position = new Vector2(Random.Range(domainMin, domainMax), Random.Range(rangeMin, rangeMax));
        }
        for (int i = 0; i < 70; i++)
        {
            GameObject x = Instantiate(stone);
            x.transform.position = new Vector2(Random.Range(domainMin, domainMax), Random.Range(rangeMin, rangeMax));
        }
        for(int i = 0; i < 60; i++)
        {
            GameObject x = Instantiate(grass);
            x.transform.position = new Vector2(Random.Range(domainMin, domainMax), Random.Range(rangeMin, rangeMax));
        }
    }
}
