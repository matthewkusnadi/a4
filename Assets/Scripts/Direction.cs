using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Direction : MonoBehaviour
{
    public Sprite rightSprite;
    public Sprite leftSprite;
    public Sprite upSprite;
    public Sprite downSprite;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Face(Vector3 dir)
    {
        const float eps = 0.01f; 

        if (dir.x > eps)      sr.sprite = rightSprite;
        else if (dir.x < -eps) sr.sprite = leftSprite;
        else if (dir.y > eps)  sr.sprite = upSprite;
        else if (dir.y < -eps) sr.sprite = downSprite;
    }
}
