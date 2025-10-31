using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetCanvasAsParent : MonoBehaviour
{
    private void Awake()
    {
        transform.SetParent(GameObject.Find("Canvas").transform);

    }
    public void Destroy()
    {
        Destroy(gameObject);
    }
}
