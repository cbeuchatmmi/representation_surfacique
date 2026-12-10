
using UnityEngine;
using System.Collections.Generic;

public class OFFMeshProcessor : MonoBehaviour
{
    public OFFMeshData meshData;

    public void CentrerMaillage()
    {
        if (meshData.vertices.Count == 0)
            return;

        Vector3 centre = Vector3.zero;

        foreach (Vector3 sommet in meshData.vertices)
        {
            centre += sommet;
        }

        centre /= meshData.vertices.Count;
        
        Debug.Log("Centre avant centrage : " + centre);

        for (int i = 0; i < meshData.vertices.Count; i++)
        {
            meshData.vertices[i] -= centre;
        }

        Debug.Log("Maillage centre : " + centre);
    }

    public void NormaliserMaillage()
    {
        float valeurMax = 0f;

        foreach (Vector3 sommet in meshData.vertices)
        {
            valeurMax = Mathf.Max(valeurMax, Mathf.Abs(sommet.x));
            valeurMax = Mathf.Max(valeurMax, Mathf.Abs(sommet.y));
            valeurMax = Mathf.Max(valeurMax, Mathf.Abs(sommet.z));
        }


        if (valeurMax == 0f)
            return;

        for (int i = 0; i < meshData.vertices.Count; i++)
        {
            meshData.vertices[i] /= valeurMax;
        }

        Vector3 minimum = meshData.vertices[0];
        Vector3 maximum = meshData.vertices[0];

        foreach (Vector3 sommet in meshData.vertices)
        {
            minimum = Vector3.Min(minimum, sommet);
            maximum = Vector3.Max(maximum, sommet);
        }

        Debug.Log("Coordonnees minimales : " + minimum);
        Debug.Log("Coordonnees maximales : " + maximum);
        
        Debug.Log("Maillage normalise !");
    }

    public void CalculerNormales()
    {
        meshData.normals.Clear();

        foreach (int[] face in meshData.faces)
        {
            Vector3 a = meshData.vertices[face[0]];
            Vector3 b = meshData.vertices[face[1]];
            Vector3 c = meshData.vertices[face[2]];

            // Calcul du produit vectoriel
            Vector3 normale = Vector3.Cross(b - a, c - a);

            // Normalisation de la normale
            normale.Normalize();

            meshData.normals.Add(normale);
            Debug.Log("Normale du triangle " + meshData.normals.Count + " : " + normale);
        }

        Debug.Log("Normales calculees : " + meshData.normals.Count);
    }
}
