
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
    [SerializeField] Vector3 worldPosition;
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
        GetComponent<NavMeshAgent>().updateRotation = true;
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
        if (Vector3.Distance(transform.position, nodePos) > nodeDistanceBuffer)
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
     
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        var hit = new RaycastHit();

        if(Physics.Raycast(ray, out hit))
        {
            nodePos = hit.point;
        }
        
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
      //  transform.LookAt(new Vector3(nodePos.x, transform.position.y, nodePos.z));
    }

    void CheckForMoveMent()
    {
        if(transform.position == oldPos)
        {
            isMoving = false;
        }
    }
}

