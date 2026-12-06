using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // 2D
    public bool IsTwoD = true;
    // 3D
    public GameObject target;
    private float speed = 5;
    private float currentAngleY = 0;
    private float currentAngleX = 0;
    public float moveSpeedX = 250;
    public float moveSpeedY = 40;
    public float moveSpeedZ = 250;

    // Start is called before the first frame update
    void Start()
    {
        Camera.main.GetComponent<Camera>().orthographic = true;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null) target = GameObject.Find("BaseTile");
        if (IsTwoD)
        {
            Camera.main.GetComponent<Camera>().orthographic = true;
            if (Camera.main.transform.rotation.y != 0)
            {
                var rot = new Vector3(90, 0, 0);
                Camera.main.transform.rotation = Quaternion.Euler(rot.x, rot.y, rot.z);
            }
            // 2D
            if (Camera.main.GetComponent<Camera>().orthographicSize + (Input.mouseScrollDelta.y * -1) * 5f >= 5)
                Camera.main.GetComponent<Camera>().orthographicSize += (Input.mouseScrollDelta.y * -1) * 5f;

            if (Input.GetMouseButton(2))
            {
                var yaw = Input.GetAxis("Mouse X");
                var pitch = Input.GetAxis("Mouse Y");
                this.gameObject.transform.Translate(new Vector3((-1 * yaw) * 5f, (-1 * pitch) * 5f, 0));
            }
        }
        else
        {
            Camera.main.GetComponent<Camera>().orthographic = false;
            // 3D   
            var xmove = Input.GetAxis("Mouse X");
            var ymove = Input.GetAxis("Mouse Y");
            var zmove = Input.GetAxis("Mouse ScrollWheel");
            if (Input.GetMouseButton(1))
            {
                currentAngleY += xmove * speed;
                currentAngleX += (ymove * -1) * speed;
                transform.eulerAngles = new Vector3(currentAngleX, currentAngleY, 0.0f);
            }
            if (Input.GetMouseButton(2))
            {
                if (xmove > 0.25)
                    transform.Translate(Vector3.left * (Time.deltaTime * moveSpeedX));
                if (xmove < -0.25)
                    transform.Translate(Vector3.right * (Time.deltaTime * moveSpeedX));
                if (ymove > 0.25)
                    transform.Translate(Vector3.down * (Time.deltaTime * moveSpeedY));
                if (ymove < -0.25)
                    transform.Translate(Vector3.up * (Time.deltaTime * moveSpeedY));

            }
            if (zmove > 0)
                transform.Translate(Vector3.forward * (Time.deltaTime * moveSpeedZ));
            if (zmove < 0)
                transform.Translate(Vector3.back * (Time.deltaTime * moveSpeedZ));
            // Look at target
            if (Input.GetKey(KeyCode.F))
            {
                var grid = GameObject.Find("Grid").GetComponent<TileCityManager>();
                var offsetX = grid.Map.Width / 2 * grid.Map.Blueprint;
                var offsetY = grid.Map.High / 2 * grid.Map.Blueprint;
                transform.LookAt(target.transform.position+new Vector3(offsetX, 0, offsetY));
            }
        }

    }
}
