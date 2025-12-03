using UnityEngine;

public class ItemMovement : MonoBehaviour
{
    [SerializeField] private Vector3 moveDirection = Vector3.forward;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private LayerMask conveyorLayer;
    [SerializeField] Transform itemBottom;
    [SerializeField] float conveyDistance = 0.4f;

    void Update()
    {
        if (Physics.CheckSphere(itemBottom.position, conveyDistance, conveyorLayer))
        {
            transform.position += moveDirection.normalized * (moveSpeed * Time.deltaTime);
        }
    }
}