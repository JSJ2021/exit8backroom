using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallController : MonoBehaviour
{
    GameObject wall;
    public string wallTag = "Wall";

    void Start()
    {
        wall = transform.GetChild(0).gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetWallActive(true);
        }
    }

    public void SetWallActive(bool isActive)
    {
        wall.SetActive(isActive);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
