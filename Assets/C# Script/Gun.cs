using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public float offset;
    public GameObject bullet;
    public Transform shotPos;
    private float TimeBtwShoots;
    public float startTimeBtwShoots;

    void Update()
    {
        Vector3 difference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        float rotZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f,0f, rotZ + offset);

        if (TimeBtwShoots <= 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Instantiate(bullet, shotPos.position, transform.rotation);
                TimeBtwShoots = startTimeBtwShoots;
            }
        }
        else
        {
            TimeBtwShoots -= Time.deltaTime;
        }
    }
}
