using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor;
    public bool steering;
}
public class CarController : MonoBehaviour
{

    public List<AxleInfo> axleInfos;
    public float maxMotorTorque;
    public float maxSteeringAngle;

    public void FixedUpdate()
    {
        float motor = maxMotorTorque * Input.GetAxis("Vertical");
        float steering = maxSteeringAngle * Input.GetAxis("Horizontal");

        this.transform.Translate(new Vector3(0, 0, 1 * (motor/10)));
        this.transform.Rotate(new Vector3(0, (motor < 0 ? -1 : 1) * (steering/10), 0));

    }
}
