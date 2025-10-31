
using BayatGames.SaveGameFree;
using System;
using UnityEngine;
using UnityEngine.AI;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] Vector3 directionToGo;
    public Vector3 nodePos;
    [SerializeField] float nodeDistanceBuffer;
    [SerializeField] Vector2 worldPosition;
    [SerializeField] Camera cam;
    NavMeshAgent playerAgent;
    public bool isMoving;
    public bool isByIsland;
    public float snapValue;
    Vector3 oldPos;
    public bool isInShop;

    public NavMeshPath path;

    public bool hasClearPath;
    // Start is called before the first frame update
    void Start()
    {
        nodePos = transform.position;
        playerAgent = GetComponent<NavMeshAgent>();
        path = new NavMeshPath();
    }
    private void FixedUpdate()
    {
        oldPos = transform.position;
    }
    // Update is The "loop" method. i have no clue why but changing this to Fixed Update kills the navmesh.
    void LateUpdate()
    {
      
        //make movement node at mouse click

        if (Input.GetKey(KeyCode.Mouse0) && !isInShop)
        {
            SpawnNode();
            directionToGo = nodePos - transform.position;
        }

        //always try to move
        if (Vector2.Distance(transform.position, nodePos) > nodeDistanceBuffer)
        {
            Move();
        }
        if (Input.GetKey(KeyCode.Mouse0))
        {
            isMoving = true;
        }

        CheckForMoveMent();
        Rotate();
    }
    void SpawnNode()
    {
        //method to set a coordinate to mouse's position on the screen
        Vector2 screenPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
       worldPosition = cam.ScreenToWorldPoint(screenPosition);
        nodePos = worldPosition;
        
    }
    void Move()
    {
        //Move us towards nodePos
        if (!isInShop)
        {
            playerAgent.SetDestination(nodePos);

            playerAgent.CalculatePath(nodePos, path);

            if (path.status != NavMeshPathStatus.PathComplete)
            {
                hasClearPath = false;
            }
            else
            {
                hasClearPath = true;
            }
        }
      
    }

    void Rotate()
    {
        //make players rotation look just dandy
        if(directionToGo.x < 0)
        {
            transform.rotation = Quaternion.Euler(0,180,0);
        }    else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void CheckForMoveMent()
    {
        if(transform.position == oldPos)
        {
            isMoving = false;
        }
    }
}

