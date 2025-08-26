using UnityEngine;

public class DriveCar : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _frontTireRB;
    [SerializeField] private Rigidbody2D _backTireRB;
    [SerializeField] private float _speed=150f;
    private float _moveInput;
    void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");
    }
    private void FixedUpdate()
    {
        _frontTireRB.AddTorque(-_moveInput*_speed*Time.deltaTime);
        _backTireRB.AddTorque(-_moveInput*_speed*Time.deltaTime);
    }
    public bool IsAccelerating()
    {
        float input = Input.GetAxis("Horizontal");
        return Mathf.Abs(input) > 0.01f;
    }

}
