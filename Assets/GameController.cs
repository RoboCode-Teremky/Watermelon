using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject fruitPrefab;
    private GameObject grabedFruit;

    private GameObject CreateNewFruite()
    {
        GameObject fruit = Instantiate(fruitPrefab, new Vector3(10.0f, 10.0f, 10.0f), Quaternion.identity);
        fruit.GetComponent<Rigidbody2D>().simulated = false;
        fruit.GetComponent<Collider2D>().enabled = false;
        return fruit;
    }

    void Start()
    {
        grabedFruit = CreateNewFruite();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mPos.z = 0.0f;
        mPos.y = 5.0f;
        grabedFruit.transform.position = mPos;
        if (Input.GetMouseButtonDown(0))
        {
            grabedFruit.GetComponent<Rigidbody2D>().simulated = true;
            grabedFruit.GetComponent<Collider2D>().enabled = true;
            grabedFruit = CreateNewFruite();
        }
    }
}
