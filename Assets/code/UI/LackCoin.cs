using UnityEngine;

public class LackCoin : MonoBehaviour
{
    [Header("子物体动画控制器")]
    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        if(anim==null)
            anim= GetComponent<Animator>();
        anim.SetBool("isAppear", true);
    }
    public void End()
    {
        anim.SetBool("isAppear", false);
        transform.parent.gameObject.SetActive(false);
    }
}
