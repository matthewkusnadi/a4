using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Direction))]
[RequireComponent(typeof(Animator))]
public class MouseGridMove : MonoBehaviour
{
    public float speed = 4f;
    public float tileSize = 1f;
    public LayerMask wallMask;

    Vector2 dir = Vector2.right;
    Vector2 nextDir = Vector2.right;
    Rigidbody2D rb;
    Direction face;
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        face = GetComponent<Direction>();
        anim = GetComponent<Animator>();
        FaceAnim(dir);
        SnapToGrid();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow)) nextDir = Vector2.right;
        else if (Input.GetKey(KeyCode.LeftArrow)) nextDir = Vector2.left;
        else if (Input.GetKey(KeyCode.UpArrow)) nextDir = Vector2.up;
        else if (Input.GetKey(KeyCode.DownArrow)) nextDir = Vector2.down;

        if (!Blocked(nextDir) && AtIntersection()) { dir = nextDir; FaceAnim(dir); SnapToGrid(); }

        if (Blocked(dir)) { rb.velocity = Vector2.zero; return; }

        rb.velocity = dir * speed;
    }

    bool Blocked(Vector2 d)
    {
        Vector2 p = rb.position;
        float dist = tileSize * 0.51f;
        RaycastHit2D hit = Physics2D.Raycast(p, d, dist, wallMask);
        return hit.collider != null;
    }

    bool AtIntersection()
    {
        Vector2 p = rb.position;
        float gx = Mathf.Round(p.x / tileSize) * tileSize;
        float gy = Mathf.Round(p.y / tileSize) * tileSize;
        float tol = 0.05f;
        return Mathf.Abs(p.x - gx) <= tol && Mathf.Abs(p.y - gy) <= tol;
    }

    void SnapToGrid()
    {
        Vector2 p = rb.position;
        p.x = Mathf.Round(p.x / tileSize) * tileSize;
        p.y = Mathf.Round(p.y / tileSize) * tileSize;
        rb.position = p;
    }

    void FaceAnim(Vector2 d)
    {
        if (d == Vector2.right) { face.Face(Vector3.right); anim.Play("WalkRight"); }
        else if (d == Vector2.left) { face.Face(Vector3.left); anim.Play("WalkLeft"); }
        else if (d == Vector2.up) { face.Face(Vector3.up); anim.Play("WalkUp"); }
        else if (d == Vector2.down) { face.Face(Vector3.down); anim.Play("WalkDown"); }
    }
}
