using UnityEngine;
using UnityEngine.InputSystem;


public class
    Player : MonoBehaviour
{
    private InputAction moveInput;
    //public float force;
    public float speed;
    public float jumpPower;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Player Physics")]
    public Rigidbody2D myBody;
    private Vector2 inputForce;
    private HingeJoint2D ropeJoint;

    [Header("Ground Check")]
    public Transform groundChecker;
    public float checkSize;
    public LayerMask groundLayer;
    
    [Header("Rope Swing")] 
    public float ropeSwingForce;
    public float ropeJumpForce;
    private GameObject ignoreRopeParent; //let go from the rope when you jump/dont regrab rope
    
    [Header("Player States")]
    private bool onGround;
    private bool isSwinging;

    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        animator = GetComponent<Animator>();
        
        //rope swing
        if (myBody == null) myBody = GetComponent<Rigidbody2D>();
        ropeJoint = GetComponent<HingeJoint2D>();
        ropeJoint.enabled = false;
    }


    void Update()
    {
        inputForce = moveInput.ReadValue<Vector2>();
        animator.SetFloat("speed", myBody.linearVelocity.magnitude); //for walking animation
        
        //rope swing jump off 
        if (isSwinging && inputForce.y > 0)
        {
            DetachFromRope(); //detachfromrope function begins
        }
    }


        void FixedUpdate() //physics
    {
        if (!isSwinging)
        {
            onGround = Physics2D.OverlapCircle(groundChecker.position, checkSize, groundLayer); 
        }

        if (onGround && ignoreRopeParent != null) ; //FIXED: player can grab rope again after they land 
        {
            ignoreRopeParent = null;
        }
        if (isSwinging)
        {
            myBody.AddForce(new Vector2(inputForce.x * ropeSwingForce, 0f)); //use force to move on swing
            animator.SetBool("Is Jumping", false);
        }
        else
        {
            //movement
            myBody.linearVelocityX = inputForce.x * speed;

            //jump
            if (inputForce.y > 0 && onGround)
            {
                myBody.linearVelocityY = inputForce.y * jumpPower;
                onGround = false;
            }

            animator.SetBool("Is Jumping", !onGround);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isSwinging && collision.CompareTag("Rope"))
        {
            if (ignoreRopeParent != null && collision.transform.parent != null &&
                collision.transform.parent.gameObject == ignoreRopeParent)
            {
                return;
            }

            AttachToRope(collision.GetComponent<Rigidbody2D>());
        }
    }
    
    //player attaches to rope when swinging is true, and on ground is false. 
    private void AttachToRope(Rigidbody2D ropeSegmentRb)
    {
        if (ropeSegmentRb == null) return;

        isSwinging = true;
        onGround = false;
        ropeJoint.enabled = true;
        ropeJoint.connectedBody = ropeSegmentRb; //connected body references the rigidbody of the rope!
        ropeJoint.connectedAnchor = Vector2.zero; //anchor connected to rigidbody
    }
        
    
    //let go function
    private void DetachFromRope()
    {
        isSwinging = false;

        if (ropeJoint.connectedBody != null && ropeJoint.connectedBody.transform.parent != null)
        {
           ignoreRopeParent = ropeJoint.connectedBody.transform.parent.gameObject;
        }

        ropeJoint.connectedBody = null;
        ropeJoint.enabled = false;

    
        //myBody.linearVelocityY = ropeJumpForce;
    }
        
        
}