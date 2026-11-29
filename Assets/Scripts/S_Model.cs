using UnityEngine;

public class S_Model : MonoBehaviour
{
    public S_Movement movementScript;
    public Mesh feetMesh;
    public Mesh wheelMesh;
    public SO_PlayerData playerData;

    private MeshFilter currentMesh;
    private MeshRenderer currentMeshRenderer;

    public Material[] feetMaterials;
    public Material[] wheelMaterials;

    void Start()
    {
        currentMesh = GetComponent<MeshFilter>();
        currentMeshRenderer = GetComponent<MeshRenderer>();

        if (playerData.feet)
        {
            currentMesh.mesh = feetMesh;
            currentMeshRenderer.materials = feetMaterials;
            movementScript.meshYOffset = 0.9f;
        }
        else
        {
            currentMesh.mesh = wheelMesh;
            currentMeshRenderer.materials = wheelMaterials;
            movementScript.meshYOffset = 0.54f;
        }
        
    }
}
