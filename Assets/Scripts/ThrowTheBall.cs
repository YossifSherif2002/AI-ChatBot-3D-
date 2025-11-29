using UnityEngine;

public class ThrowTheBall : MonoBehaviour
{
    [SerializeField] private GameObject ball_prefab;
    [SerializeField] private Transform throwing_point;
    [SerializeField] private Vector3 throwing_velocity;
    [SerializeField] private Animator teacher_anim;
    [SerializeField] private ButtonManager button_manager;

    private Rigidbody ball_rb;
    private GameObject ball_inst;

    public void ThrowIt()
    {
        ball_inst = Instantiate(ball_prefab, throwing_point.position, Quaternion.identity);
        ball_rb = ball_inst.GetComponent<Rigidbody>();
        ball_rb.AddForce(throwing_velocity, ForceMode.Impulse);
        teacher_anim.SetBool("IsThrowing", false);
        if (!button_manager.ispaused)
        {
            teacher_anim.SetBool("IsTalking", true);
        }
    }
}
