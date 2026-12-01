using UnityEngine;

public class LiftTrigger : MonoBehaviour
{
    private SliderJoint2D _sliderJoint;
    void Start()
    {
        _sliderJoint = GetComponent<SliderJoint2D>();
    }

    private void OnTriggerEnter2D (Collider2D collision)
    {
        Debug.Log("in");
        if(collision.tag == "GroundTrigger")
        {
            JointMotor2D motor = _sliderJoint.motor;
            motor.motorSpeed = -1.0f;
            _sliderJoint.motor = motor;
        }
    }

    private void OnTriggerExit2D (Collider2D collision)
    {
        Debug.Log("out");
        if(collision.tag == "GroundTrigger")
        {
            JointMotor2D motor = _sliderJoint.motor;
            motor.motorSpeed = 1.0f;
            _sliderJoint.motor = motor;
        }
    }
}
