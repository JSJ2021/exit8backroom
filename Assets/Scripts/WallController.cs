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
        Debug.Log($"[WALL CONTROLLER] 벽 활성화 상태 변경: {isActive}");
        wall.SetActive(isActive);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
