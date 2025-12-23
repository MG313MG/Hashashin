using System.Collections;
using TreeEditor;
using UnityEngine;

public class Player_Hashashin : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private CapsuleCollider2D CC;
    private BoxCollider2D BC;

    public enum Player_Hashashin_Mode
    {
        idle,
        walk,
        jump_fall_jump_attak,
        attak1,
        attak2,
        attak3,
        dash,
        roll,
        defence,
        sit,
        hurt,
        dead,
    }

    public Player_Hashashin_Mode player_mode;

    [Header("Health, Speed, Stamina ,xScale and Jump")]
    [SerializeField] private float Health;
    [SerializeField] private float Speed;
    [SerializeField] private float Jump;
    [SerializeField] private float Stamina;
    [SerializeField] private float xScale;
    [Header("Animatins variable")]
    [SerializeField] private float Animation_F_IWR;
    [SerializeField] private float Animation_F_JF_JA;
    [SerializeField] private bool Animation_B_HD;
    [SerializeField] private bool Animation_B_JF_JA;
    [SerializeField] private bool Animation_B_Crush;
    [SerializeField] private bool Animation_B_R;
    [SerializeField] private bool Animation_B_D;
    [SerializeField] private bool Animation_B_A1;
    [SerializeField] private bool Animation_B_A2;
    [SerializeField] private bool Animation_B_A3;
    [Header("Layers")]
    [SerializeField] private LayerMask Ground_Layer;
    [SerializeField] private LayerMask Platform_Layer;
    [Header("CheckDistances")]
    [SerializeField] private float GroundCheckDistance;
    [SerializeField] private float WallCheckDistance;
    [Header("Boolians")]
    [SerializeField] private bool FaceRight;
    [SerializeField] private bool isGround;
    [SerializeField] private bool isPlatform;
    [SerializeField] private bool isWall;
    [SerializeField] private bool Right_Click_is_Down;
    [SerializeField] private bool Left_CTRL_is_Down;
    [SerializeField] private bool Can_Jump;
    [SerializeField] private bool Attaking;
    [Header("Floats")]
    [SerializeField] private float FaceDir;
    [SerializeField] private float Attak_Level;
    [SerializeField] private float Attak_Level_Timer;
    [SerializeField] private float Time_To_Set_Zero_Attak_Level;

    private bool CheckNoButtonDown;

    
    void Start()
    {
        anim = GetComponent<Animator>();
        CC = GetComponent<CapsuleCollider2D>();
        BC = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        player_mode = Player_Hashashin_Mode.idle;

        xScale = transform.localScale.x;

        Attak_Level = 1;

        FaceRight = true;
        Right_Click_is_Down = false;
        Animation_B_D = false;
        Animation_B_A1 = false;
        Animation_B_A2 = false;
        Animation_B_A3 = false;
    }

    
    void Update()
    {
        
        Set_Animations();

        Handle_Speed();

        HandleCollisions();

        Set_Value_and_IEnumerator();

        SetFace();

        Handle_idle_Mode();

        Handle_Walk();

        Handle_Roll();

        if(Input.GetKeyDown(KeyCode.LeftControl))
            Handle_Defence();

        if(Input.GetKeyDown(KeyCode.Space))
            Handle_Jumping_and_Falling();

        if (Input.GetMouseButtonDown(0))
            Handle_Attaks();

        Switch_On_Mods();
    }

    private void Set_Value_and_IEnumerator()
    {
        if (!isGround)
        {
            Animation_B_JF_JA = true;
        }
        if (isGround)
        {
            Animation_B_JF_JA = false;
        }
        if (Input.GetMouseButton(1))
        {
            StartCoroutine(Set_True_Right_Click());
        }
        if (!Input.GetMouseButton(1))
        {
            Right_Click_is_Down = false;
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            StartCoroutine(Set_True_Left_CTRL());
        }
        if (!Input.GetKey(KeyCode.LeftControl) && Input.GetKeyUp(KeyCode.LeftControl))
        {
            Left_CTRL_is_Down = false;
        }
        if (isGround)
        {
            Can_Jump = true;
        }
        CheckNoButtonDown = !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1) && !Input.GetMouseButtonDown(2) && !Input.anyKey;
    }

    private void Handle_Speed()
    {
        rb.linearVelocity = new Vector2(Speed * FaceDir, rb.linearVelocity.y);
    }

    private void Set_Animations()
    {
        anim.SetFloat("F_idle_Walk_Roll", Animation_F_IWR);
        anim.SetFloat("F_Jump_Fall_J-Attak", Animation_F_JF_JA);
        anim.SetBool("B_Jump_Fall_J-Attak", Animation_B_JF_JA);
        anim.SetBool("B_Roll", Animation_B_R);
        anim.SetBool("B_Defence", Animation_B_D);
        anim.SetBool("B_Crush",Animation_B_Crush);
        anim.SetBool("B_A1", Animation_B_A1);
        anim.SetBool("B_A2", Animation_B_A2);
        anim.SetBool("B_A3", Animation_B_A3);
    }

    private void Switch_On_Mods()
    {
        switch (player_mode)
        {
            case Player_Hashashin_Mode.idle:
                Animation_F_IWR = 0;
                Speed = 0;
                break;
            case Player_Hashashin_Mode.walk:
                Animation_F_IWR = 1;
                Speed = 6;
                break;
            case Player_Hashashin_Mode.roll:
                if (!Right_Click_is_Down)
                {
                    Animation_B_R = true;
                    StartCoroutine(End_Roll());
                    if (Animation_B_R)
                    {
                        Speed = 20;
                    }
                }
                break;
            case Player_Hashashin_Mode.defence:
                Animation_B_D = true;
                StartCoroutine(End_Defence());
                if (Animation_B_D)
                {
                    Speed = 0;
                }
                break;
            case Player_Hashashin_Mode.jump_fall_jump_attak:
                if (rb.linearVelocity.y > 0)
                    Animation_F_JF_JA = 0;
                if (rb.linearVelocity.y <= 0)
                    Animation_F_JF_JA = 1;
                if (Input.GetMouseButton(0))
                    Animation_F_JF_JA = 2;
                break;
            case Player_Hashashin_Mode.attak1:
                Animation_B_A1 = true;
                StartCoroutine(Set_False_B_A1());
                break;
            case Player_Hashashin_Mode.attak2:
                Animation_B_A2 = true;
                StartCoroutine(Set_False_B_A2());
                break;
            case Player_Hashashin_Mode.attak3:
                Animation_B_A3 = true;
                StartCoroutine(Set_False_B_A3());
                break;
            case Player_Hashashin_Mode.sit:
                Animation_F_IWR = 2;
                break;
        }
    }

    private void Handle_Attaks()
    {
        if (Input.GetMouseButtonDown(0) && isGround)
        {
            Attak_Level_Timer = 0;
            Attaking = true;
            if (Attak_Level == 1)
            {
                player_mode = Player_Hashashin_Mode.attak1;
            }
            if (Attak_Level == 2)
            {
                player_mode = Player_Hashashin_Mode.attak2;
            }
            if (Attak_Level == 3)
            {
                player_mode = Player_Hashashin_Mode.attak3;
            }
            if (!Animation_B_A1 && !Animation_B_A2 && !Animation_B_A3)
            {
                Attak_Level += 1;
                if (Attak_Level > 4)
                    Attak_Level = 1;
            }
        }
        if (Attaking)
        {
            Attak_Level_Timer += 1 * Time.deltaTime;
            if (Attak_Level_Timer > Time_To_Set_Zero_Attak_Level)
            {
                Attaking = false;
                Attak_Level = 1;
                Attak_Level_Timer = 0;
            }
        }
    }

    private void Handle_Jumping_and_Falling()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            if (Can_Jump)
            {
                player_mode = Player_Hashashin_Mode.jump_fall_jump_attak;
                rb.linearVelocity = new Vector2(Speed, Jump);
            }
            Can_Jump = false;
        }
        if (Input.GetKeyDown(KeyCode.A) && !isGround)
            Speed = 6;
        if (Input.GetKeyDown(KeyCode.D) && !isGround)
            Speed = 6;
    }

    private void Handle_Defence()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            player_mode = Player_Hashashin_Mode.defence;
        }
    }

    private void Handle_idle_Mode()
    {
        if (CheckNoButtonDown && isGround)
        {
            player_mode = Player_Hashashin_Mode.idle;
        }
    }

    private void Handle_Roll()
    {
        if (Input.GetKey(KeyCode.D) && Input.GetMouseButton(1))
        {
            FaceRight = true;
            player_mode = Player_Hashashin_Mode.roll;
        }
        if (Input.GetKey(KeyCode.A) && Input.GetMouseButton(1))
        {
            FaceRight = false;
            player_mode = Player_Hashashin_Mode.roll;
        }
    }

    private void Handle_Walk()
    {
        if (Input.GetKey(KeyCode.D) && isGround && !Attaking)
        {
            FaceRight = true;
            player_mode = Player_Hashashin_Mode.walk;
        }
        if (Input.GetKey(KeyCode.A) && isGround && !Attaking)
        {
            FaceRight = false;
            player_mode = Player_Hashashin_Mode.walk;
        }
    }

    private void HandleCollisions()
    {
        isGround = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 0.8f), Vector2.down, GroundCheckDistance, Ground_Layer);
        isPlatform = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 0.8f), Vector2.down, GroundCheckDistance, Platform_Layer);
    }

    private void SetFace()
    {
        if (FaceRight)
        {
            FaceDir = 1;
        }
        else
        {
            FaceDir = -1;
        }
        transform.localScale = new Vector3(xScale * FaceDir, transform.localScale.y, transform.localScale.z);
    }

    private IEnumerator End_Roll()
    {
        yield return new WaitForSeconds(0.35f);
        Animation_B_R = false;
        Speed = 6;
    }
    private IEnumerator End_Defence ()
    {
        yield return new WaitForSeconds(0.4f);
        Animation_B_D = false;
    }
    private IEnumerator Set_True_Right_Click()
    {
        yield return new WaitForSeconds(0.5f);
        Right_Click_is_Down = true;
    }
    private IEnumerator Set_True_Left_CTRL()
    {
        yield return new WaitForSeconds(0.5f);
        Left_CTRL_is_Down = true;
    }
    private IEnumerator False_Animation_B_A1()
    {
        yield return new WaitForSeconds(0.5f);
        Animation_B_A1 = false;
    }
    private IEnumerator False_Animation_B_A2()
    {
        yield return new WaitForSeconds(0.5f);
        Animation_B_A2 = false;
    }
    private IEnumerator False_Animation_B_A3()
    {
        yield return new WaitForSeconds(1f);
        Animation_B_A3 = false;
    }
    private IEnumerator Set_False_B_A1 () 
    {
        yield return new WaitForSeconds (0.5f);
        Animation_B_A1 = false;
    }
    private IEnumerator Set_False_B_A2 () 
    {
        yield return new WaitForSeconds (0.5f);
        Animation_B_A2 = false;
    }
    private IEnumerator Set_False_B_A3 () 
    {
        yield return new WaitForSeconds (1f);
        Animation_B_A3 = false;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(new Vector3(transform.position.x, transform.position.y - 0.8f, transform.position.z), new Vector3(transform.position.x, transform.position.y - GroundCheckDistance, transform.position.z));
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(transform.position.x, transform.position.y - 0.8f, transform.position.z), new Vector3(transform.position.x, transform.position.y - GroundCheckDistance, transform.position.z));

    }
}
