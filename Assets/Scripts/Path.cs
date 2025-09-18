using UnityEngine;

[RequireComponent(typeof(Direction))]
public class PacStudentStepMove : MonoBehaviour
{
    public float stepTime = 0.5f;     
     public float tileSize = 1f;     
    public float startDelay = 3.5f;   

    public int rightSteps = 5;
    public int downSteps = 4;
    public int leftSteps = 5;
    public int upSteps = 4;

    private int side = 0;           
    private int moved = 0;          
    private float timer = 0f;
    private bool started = false;   
    private float delayTimer = 0f;

    private Direction direction;    

    void Start()
    {
        direction = GetComponent<Direction>();
        direction.Face(Vector3.right); 
    }

    void Update()
    {
        
        if (!started)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= startDelay)
            {
                started = true;
                timer = 0f;
            }
            return;
        }

        
        timer += Time.deltaTime;

        if (timer >= stepTime)
        {
            timer = 0f;

            Vector3 moveDir = Vector3.zero;
            int stepsNeeded = 0;

            if (side == 0) { moveDir = Vector3.right; stepsNeeded = rightSteps; }
            if (side == 1) { moveDir = Vector3.down;  stepsNeeded = downSteps; }
            if (side == 2) { moveDir = Vector3.left;  stepsNeeded = leftSteps; }
            if (side == 3) { moveDir = Vector3.up;    stepsNeeded = upSteps; }

            transform.position += moveDir * tileSize;
            moved++;

            // finished one side
            if (moved >= stepsNeeded)
            {
                moved = 0;
                side++;

                if (side > 3) side = 0;

                // update sprite when turning
                if (side == 0) direction.Face(Vector3.right);
                if (side == 1) direction.Face(Vector3.down);
                if (side == 2) direction.Face(Vector3.left);
                if (side == 3) direction.Face(Vector3.up);
            }
        }
    }
}
