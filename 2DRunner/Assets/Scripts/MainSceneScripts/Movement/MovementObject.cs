using UnityEngine;

public class MovementObject : MonoBehaviour
{
    [SerializeField] private float _speedModifer = 1;

    private SceneController _sceneController;
    private Rigidbody2D _rb;

    private void Start()
    {
        _sceneController = FindObjectOfType<SceneController>();
        _rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        MoveObject();
    }

    private void MoveObject()
    {
        _rb.velocity = new Vector2(0, -1 * _sceneController.globalSpeed * _speedModifer);
    }
}
