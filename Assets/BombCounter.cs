using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombCounter : MonoBehaviour
{
    [SerializeField]
    GameObject[] counters;
    public void UpdateCounter(int num)
    {
        switch (num)
        {
            case 0:
                counters[0].gameObject.SetActive(false);
                counters[1].gameObject.SetActive(false);
                counters[2].gameObject.SetActive(false);
                break;
            case 1:
                counters[0].gameObject.SetActive(true);
                counters[1].gameObject.SetActive(false);
                counters[2].gameObject.SetActive(false);
                break;
            case 2:
                counters[0].gameObject.SetActive(true);
                counters[1].gameObject.SetActive(true);
                counters[2].gameObject.SetActive(false);
                break;
            case 3:
                counters[0].gameObject.SetActive(true);
                counters[1].gameObject.SetActive(true);
                counters[2].gameObject.SetActive(true);
                break;
        }
    }
}
