using UnityEngine;

public class CrystalAnim : MonoBehaviour
{
    private Animator anim;

    private void Start()
    {
        anim=GetComponent<Animator>();
    }

    public void Hurt()
    {
        anim.SetBool("isHurt", true);
    }

    public void End()
    {
        anim.SetBool("isHurt", false);
    }
}
