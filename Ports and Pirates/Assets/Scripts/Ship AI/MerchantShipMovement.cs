

using System;
using UnityEngine;
using UnityEngine.AI;
public class MerchantShipMovement : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] Vector3 directionToGo;
    public Vector3 nodePos;
    public float nodeDistanceBuffer;
    NavMeshAgent shipAgent;
    public bool isMoving;
    public bool isByIsland;
    public float snapValue;
    Vector3 oldPos;

    public Vector2 destination;
    public NavMeshPath path;

    public bool hasClearPath;
    // Start is called before the first frame update
    void Awake()
    {
        nodePos = transform.position;
        shipAgent = GetComponent<NavMeshAgent>();
        path = new NavMeshPath();

        SpawnNode();
        directionToGo = nodePos - transform.position;
    }
    private void FixedUpdate()
    {
        oldPos = transform.position;
    }
    // Update is The "loop" method. i have no clue why but changing this to Fixed Update kills the navmesh.
    void LateUpdate()
    {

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
       nodePos = destination;
    }
    void Move()
    {
        //Move us towards nodePos
            shipAgent.SetDestination(nodePos);
            shipAgent.CalculatePath(nodePos, path);

            if (path.status != NavMeshPathStatus.PathComplete)
            {
                hasClearPath = false;
            }
            else
            {
                hasClearPath = true;
            }
    }

    void Rotate()
    {
        //make players rotation look just dandy
        if (directionToGo.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void CheckForMoveMent()
    {
        if (transform.position == oldPos)
        {
            isMoving = false;
        }
    }
}

