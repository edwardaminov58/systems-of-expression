using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEditor.AnimatedValues;
using UnityEditor.Experimental;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class lightning : MonoBehaviour
{
    //public Light dir1;
    //public Light dir2;

    //public float flashSpeed;
    public Animator anim1;
    public Animator anim2;
    public Animator[] animArray;
     // Start is called before the first frame update
    void Start()
    {
        animArray = GetComponentsInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        StartCoroutine(Lightning());
        
    }

    IEnumerator Lightning()
    {
        while (true) { 
            int n = Random.Range(2, 7);
            yield return new WaitForSeconds(n);
            int r = Random.Range(0, 3);

            switch (r)
            {
                case 0:
                    anim1.Play("lightning11", -1, 0);
                    break;
                case 1:
                    anim2.Play("lightning2", -1, 0);
                    break;
                case 2:
                    foreach (Animator anim in animArray)
                    {
                        anim.Play("rainlight", -1, 0);
                    }
                    break;
            }
            
            yield return null;
        }

    }
}
