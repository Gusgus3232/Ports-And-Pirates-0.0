using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterOffse : MonoBehaviour
{
    public Material mat;
    public float offsetAmount;
    public float offsetRate;

    float fistOffset;
   
    private void Awake()
    {
        InvokeRepeating("Offset", offsetRate, offsetRate);
        fistOffset = offsetAmount;
    }
    void Offset()
    {
        Renderer rend = GetComponent<Renderer>();
        rend.material.SetTextureOffset("_MainTex", new Vector2(offsetAmount, 0));
        offsetAmount += fistOffset;
    }
}
