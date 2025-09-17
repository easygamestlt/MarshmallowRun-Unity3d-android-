using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    private AudioSource _sound;

    private Vector3 _directionPosition = new Vector2(0, -4.0f);
    private bool _isChangeDirection = false;
    private enum Directions: int
    {
        Left = -1,
        Right = 1,
        Centre = 0
    }
    private Directions _direction;
    private void Start()
    {
        _sound = GetComponent<AudioSource>();
        _direction = Directions.Centre;
    }
    private void Update()
    {
        if (Input.touchCount > 0 && Time.timeScale > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                _isChangeDirection = false;
            if (touch.phase == TouchPhase.Moved)
            {
                if (!_isChangeDirection)
                {
                    ChangeSide(touch.deltaPosition.x);
                    _isChangeDirection = true;
                }
            }
            if (touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended)
                _isChangeDirection = false;  
        }  
    }
    private void FixedUpdate()
    {
        transform.position = Vector2.LerpUnclamped(transform.position, _directionPosition, 0.3f);
    }

    private void ChangeSide(float deltaPos)
    {
        if (deltaPos < 0)
        {
            if (Directions.Centre == _direction)
            {
                _direction = Directions.Left;
                _directionPosition.x = -3.0f;
                _sound.pitch = Random.Range(0.9f, 1.1f);
                _sound.Play();
            }
            else if (Directions.Right == _direction)
            {
                _direction = Directions.Centre;
                _directionPosition.x = 0.0f;
                _sound.pitch = Random.Range(0.9f, 1.1f);
                _sound.Play();
            }
        }
        else if (deltaPos > 0)
        {
            if (Directions.Centre == _direction)
            {
                _direction = Directions.Right;
                _directionPosition.x = 3.0f;
                _sound.pitch = Random.Range(0.9f, 1.1f);
                _sound.Play();
            }
            else if (Directions.Left == _direction)
            {
                _direction = Directions.Centre;
                _directionPosition.x = 0.0f;
                _sound.pitch = Random.Range(0.9f, 1.1f);
                _sound.Play();
            }
        }
    }
}