using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
 [SerializeField] private List<Animator> items = new List<Animator>();

public void PlayAnimations()
    {
        foreach (Animator animator in items)
        {
            if (animator != null)
            {
                animator.SetTrigger("Play");
            }
        }
    }



}
