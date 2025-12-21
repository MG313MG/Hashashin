using System.Collections;
using UnityEngine;

public class Bat_Enemy : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    public enum Bat_Modes
    {
        Sleep,
        Wake_Up,
        Fly,
        Hurt,
        Die,
        Attak1,
        Attak2
    }
    [Header("Bat_Modes")]
    [SerializeField] Bat_Modes Bat_Mode;
    [Header("Health,MaxHealth and Speed")]
    [SerializeField] private float Health;
    [SerializeField] private float MaxHealth;
    [SerializeField] private float Speed;
    [Header("Animations")]
    [SerializeField] private bool Animation_B_W_U;
    [SerializeField] private bool Animation_B_F;
    [Header("Check Distances")]
    [SerializeField] private float Player_Check_Distance;
    [SerializeField] private float Wall_Check_Distance;
    [Header("layers")]
    [SerializeField] private LayerMask Player_layer;
    [SerializeField] private LayerMask Wall_Layer;
    [Header("Boolians")]
    [SerializeField] private bool PlayerisLeft;
    [SerializeField] private bool PlayerisRight;
    [SerializeField] private bool WallisForWard;
    [SerializeField] private bool FaceRight;
    [Header("Floats")]
    [SerializeField] private float FaceDir;
    [SerializeField] private float xScale;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        xScale = transform.localScale.x;
    }

    void Update()
    {
        anim.SetBool("Animation_Wake_Up", Animation_B_W_U);
        anim.SetBool("Animation_Fly", Animation_B_F);

        rb.linearVelocity = new Vector2(Speed * FaceDir, rb.linearVelocity.y);

        if (!PlayerisRight && !PlayerisLeft)
        {
            Bat_Mode = Bat_Modes.Sleep;
        }

        if ((PlayerisLeft || PlayerisRight) && !Animation_B_F)
        {
            Bat_Mode = Bat_Modes.Wake_Up;
        }

        switch (Bat_Mode)
        {
            case Bat_Modes.Sleep:
                Animation_B_F = false;
                Animation_B_W_U = false;
                Speed = 0;
                break;
            case Bat_Modes.Wake_Up:
                Animation_B_W_U = true;
                Speed = 0;
                StartCoroutine(Start_Fly());
                break;
            case Bat_Modes.Fly:
                Animation_B_F = true;
                Speed = 10;
                break;
        }

        Handle_Collisions();

        SetFace();
    }

    private void Handle_Collisions()
    {
        PlayerisLeft = Physics2D.Raycast(transform.position, Vector2.left, Player_Check_Distance, Player_layer);
        PlayerisRight = Physics2D.Raycast(transform.position, Vector2.right, Player_Check_Distance, Player_layer);
        WallisForWard = Physics2D.Raycast(transform.position, Vector2.left * FaceDir, Wall_Check_Distance, Wall_Layer);
    }

    private void SetFace()
    {
        if (WallisForWard)
        {
            FaceRight = !FaceRight;
        }
        if (PlayerisLeft)
        {
            FaceRight = false;
        }
        if (PlayerisRight)
        {
            FaceRight = true;
        }
        if (FaceRight)
        {
            FaceDir = -1;
        }
        else
        {
            FaceDir = 1;
        }
        transform.localScale = new Vector3(xScale * FaceDir, transform.localScale.y, transform.localScale.z);
    }
    private IEnumerator Start_Fly()
    {
        yield return new WaitForSeconds(1.2f);
        Bat_Mode = Bat_Modes.Fly;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x - Player_Check_Distance, transform.position.y, transform.position.z));
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + Player_Check_Distance, transform.position.y, transform.position.z));
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x - Wall_Check_Distance * FaceDir, transform.position.y, transform.position.z));
    }
}
