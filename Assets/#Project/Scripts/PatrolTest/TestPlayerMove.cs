using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class TestPlayerMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0f, z).normalized;
        controller.SimpleMove(move * moveSpeed);
    }
}