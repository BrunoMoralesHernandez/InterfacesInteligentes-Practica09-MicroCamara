using UnityEngine;

public class HeroChase : MonoBehaviour
{
    public float speed = 3f;
    public Transform target;

    private Rigidbody myRigidbody;
    private Vector3 movement;
    private Vector3 lookDirection;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody>();
        if (!myRigidbody || !myRigidbody.isKinematic)
        {
            Debug.LogError(name + ": ¡El objeto debe tener un Rigidbody marcado como isKinematic!");
        }
        if (!target)
        {
            Debug.LogError(name + ": ¡No se ha asignado un objetivo (target)!");
        }
    }

    void Update()
    {
        if (!target) return;

        Vector3 direction = (target.position - transform.position).normalized;
        movement = new Vector3(direction.x, 0f, direction.z) * (speed * Time.fixedDeltaTime);

        lookDirection = target.transform.position - transform.position;
        lookDirection.y = 0f;
    }

    void FixedUpdate()
    {
        if (myRigidbody)
        {
            myRigidbody.MovePosition(transform.position + movement);
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            myRigidbody.MoveRotation(Quaternion.Slerp(myRigidbody.rotation, targetRotation, 10f * Time.fixedDeltaTime));
        }
    }
}