using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(MeshRenderer))]
public class MaterialUpdate : MonoBehaviour
{
    [SerializeField]
    private List<Material> materialsNormalForm;
    [SerializeField]
    private List<Material> materialsHeavyForm;

    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void SetMaterialNormalForm()
    {
        meshRenderer.SetMaterials(materialsNormalForm);
    }

    public void SetMaterialHeavyForm()
    {
        meshRenderer.SetMaterials(materialsHeavyForm);
    }

}