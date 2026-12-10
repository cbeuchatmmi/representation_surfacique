
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;

public class OFFMeshExporter : MonoBehaviour
{
    public OFFMeshData meshData;

    public int nombreFacesASupprimer = 2;

    public string nomFichier = "modele_modifie.off";

    public void SupprimerFaces()
    {
        int nombre = Mathf.Clamp(
            nombreFacesASupprimer,
            0,
            meshData.faces.Count
        );

        meshData.faces.RemoveRange(
            meshData.faces.Count - nombre,
            nombre
        );

        HashSet<int> sommetsUtilises = new HashSet<int>();

        foreach (int[] face in meshData.faces)
        {
            foreach (int indice in face)
            {
                sommetsUtilises.Add(indice);
            }
        }

        List<Vector3> nouveauxSommets = new List<Vector3>();

        Dictionary<int, int> correspondance =
            new Dictionary<int, int>();

        for (int i = 0; i < meshData.vertices.Count; i++)
        {
            if (sommetsUtilises.Contains(i))
            {
                correspondance.Add(i, nouveauxSommets.Count);
                nouveauxSommets.Add(meshData.vertices[i]);
            }
        }

        foreach (int[] face in meshData.faces)
        {
            for (int i = 0; i < face.Length; i++)
            {
                face[i] = correspondance[face[i]];
            }
        }

        meshData.vertices = nouveauxSommets;

        meshData.normals.Clear();

        Debug.Log("Faces restantes : " + meshData.faces.Count);
        Debug.Log("Sommets restants : " + meshData.vertices.Count);
    }

    public void ExporterOFF()
    {
        StringBuilder contenu = new StringBuilder();

        contenu.AppendLine("OFF");

        contenu.AppendLine(
            meshData.vertices.Count + " " +
            meshData.faces.Count + " 0"
        );

        foreach (Vector3 sommet in meshData.vertices)
        {
            contenu.AppendLine(
                sommet.x.ToString("R", CultureInfo.InvariantCulture) + " " +
                sommet.y.ToString("R", CultureInfo.InvariantCulture) + " " +
                sommet.z.ToString("R", CultureInfo.InvariantCulture)
            );
        }

        foreach (int[] face in meshData.faces)
        {
            contenu.Append(face.Length);

            foreach (int indice in face)
            {
                contenu.Append(" " + indice);
            }

            contenu.AppendLine();
        }

        string chemin = Path.Combine(
            Application.persistentDataPath,
            nomFichier
        );

        File.WriteAllText(chemin, contenu.ToString());

        Debug.Log("Fichier OFF exporte : " + chemin);
    }
}
