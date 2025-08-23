using UnityEngine;

public class TransformCamera : MonoBehaviour
{
    public float translateSpeed, rotateSpeed;

    public KeyCode moveLeft, moveRight, moveForward, moveBackward, moveUp, moveDown;
    public KeyCode rotateLeft, rotateRight;

    public Vector3 forwardAxis, rightAxis, upAxis;
    public Vector3 rotationAxis;    // for first-person, should be (0, 1, 0). for birds-eye, should be (0, 0, 1)

    void Update()
    {
        if (Input.GetKey(moveLeft))
        {
            transform.Translate(-rightAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(moveRight))
        {
            transform.Translate(rightAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(moveForward))
        {
            transform.Translate(forwardAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(moveBackward))
        {
            transform.Translate(-forwardAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(moveUp))
        {
            transform.Translate(upAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(moveDown))
        {
            transform.Translate(-upAxis * translateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(rotateLeft))
        {
            transform.Rotate(-rotationAxis * rotateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(rotateRight))
        {
            transform.Rotate(rotationAxis * rotateSpeed * Time.deltaTime);
        }
    }
}
