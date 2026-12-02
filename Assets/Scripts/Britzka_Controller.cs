using UnityEngine;

public class Britzka_Controller : MonoBehaviour
{
    public BoxCollider2D[] boards;
    public WheelJoint2D[] wheels;
    public Animator animator;
    public GameObject boomPrefab;

    private void OnTriggerEnter2D (Collider2D collision)
    {
        switch(collision.tag)
        {
            case "GroundTrigger": 
                {
                    Run(collision);
                    break;
                }
            case "BoomTrigger":
                {
                    StartBoom();
                    break;
                }
        }
    }

    private void OnTriggerExit2D (Collider2D collision)
    {
        if(collision.tag == "GroundTrigger")
        {
            collision.GetComponentInParent<SpriteRenderer>().sortingLayerName = "Default";
            foreach(var board in boards)
            {
                board.gameObject.SetActive(false);
            }

        }
    }

    void StopMotor ()
    {
        foreach(var wheel in wheels)
        {
            wheel.useMotor = false;
        }
    }

    void Run (Collider2D collision)
    {
        collision.GetComponentInParent<SpriteRenderer>().sortingLayerName = "PlayerInBackspace";

        foreach(var board in boards)
        {
            board.gameObject.SetActive(true);
        }
        foreach(var wheel in wheels)
        {
            wheel.useMotor = true;
        }
        Invoke("StopMotor", 3f);
    }

    void StartBoom ()
    {
        animator.Play("BritzkaBoom");
    }

    public void Boom ()
    {
        Instantiate(boomPrefab, (Vector3)gameObject.transform.position, new Quaternion());
        Destroy(gameObject);
    }
}
