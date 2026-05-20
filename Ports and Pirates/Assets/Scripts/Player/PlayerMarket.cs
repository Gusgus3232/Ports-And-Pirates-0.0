
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMarket : MonoBehaviour
{
    [SerializeField] bool isInShop;
    [SerializeField] bool isNearTown;
   
    [SerializeField] float maxInteractionDistance;

    public Transform currentTown;
    Camera mainCamera;
    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;

        if(mouse.leftButton.wasPressedThisFrame)
        {
            Vector3 mousePos = mouse.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit) &&
              
               hit.collider.gameObject.CompareTag("Town"))
            {
                currentTown = hit.transform;
            }        
        }

        if(currentTown != null && Vector3.Distance(transform.position, currentTown.transform.position) < maxInteractionDistance)
        {
            isNearTown = true;
        }
        else
        {
            isNearTown = false;
        }
    }



}
