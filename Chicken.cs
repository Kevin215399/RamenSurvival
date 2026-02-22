using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chicken : MonoBehaviour
{
    [SerializeField] private Transform visual;
    private Vector3 target;
    private float time = 0;
    private Vector3 origin;

    private void SetTarget()
    {
        origin = transform.position;
        target += new Vector3(Random.Range(-4, 4), Random.Range(-4, 4), 0);
        time = 0;
    }
    private void Start()
    {
        SetTarget();
    }
    private void Update()
    {
        time += Time.deltaTime / 3;
        transform.position = Vector3.Lerp(origin, target, Mathf.Min(time, 1));
        if (time > 2)
        {
            SetTarget();
        }
        if (time < 1)
        {
            visual.localPosition = new Vector2(0, Mathf.Abs(Mathf.Cos(time * 10)) / 4);
            visual.localScale = new Vector2((1 - Mathf.Abs(Mathf.Cos(time * 10)) / 8) * .1f, .1f);
        }
    }


}
