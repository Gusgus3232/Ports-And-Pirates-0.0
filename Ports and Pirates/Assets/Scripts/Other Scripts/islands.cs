using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class islands : MonoBehaviour
{
    public PlayerMovement player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").GetComponent< PlayerMovement >();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        player.nodePos = player.transform.position;

    }
}
