using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class genericSorting : MonoBehaviour
{
    
    MeshRenderer meshRenderer;
    public int sortingOrder;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnValidate()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = sortingOrder;
    }   
}
