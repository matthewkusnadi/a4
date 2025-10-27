using UnityEngine;

[RequireComponent(typeof(Direction))]
[RequireComponent(typeof(Animator))]
public class MouseMovement : MonoBehaviour
{
    public float speed = 3f;
    Animator anim;
    Direction dir;

    void Start()
    {
        anim = GetComponent<Animator>();
        dir = GetComponent<Direction>();
    }

    void Update()
    {
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.RightArrow))
        {
            move = Vector3.right;
            dir.Face(Vector3.right);
            anim.Play("WalkRight");
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            move = Vector3.left;
            dir.Face(Vector3.left);
            anim.Play("WalkLeft");
        }
        else if (Input.GetKey(KeyCode.UpArrow))
        {
            move = Vector3.up;
            dir.Face(Vector3.up);
            anim.Play("WalkUp");
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            move = Vector3.down;
            dir.Face(Vector3.down);
            anim.Play("WalkDown");
        }
        else
        {
            anim.Play("WalkRight"); // default idle pose, using standing right
        }

        transform.position += move * speed * Time.deltaTime;
    }
}
