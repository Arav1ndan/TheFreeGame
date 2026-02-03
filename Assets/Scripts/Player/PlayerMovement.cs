using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 5f;
    [SerializeField]
    private float _rotationSpeed = 3.0f;


    private CharacterController _characterController;


    private Vector2 _moveVector;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void MovePlayer(InputAction.CallbackContext context)
    {
        _moveVector = context.ReadValue<Vector2>();
    }
    private void Update()
    {
        Movements();
    }
    private void Movements()
    {
        Vector3 move = new Vector3(_moveVector.x, 0, _moveVector.y);
        _characterController.Move(move * _moveSpeed * Time.deltaTime);
    }
}
