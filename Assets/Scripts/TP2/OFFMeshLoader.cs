
using UnityEngine;
using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class OFFMeshLoader : MonoBehaviour
{
    public string fileName = "cube.off";

    public OFFMeshData meshData;

    void Start()
    {
        ChargerOFF();
    }

    public void ChargerOFF()
    {
        string chemin = Path.Combine(
            Application.streamingAssetsPath,
            fileName
        );

        if (!File.Exists(chemin))
        {
            Debug.LogError("Fichier OFF introuvable : " + chemin);
            return;
        }

        string contenu = File.ReadAllText(chemin);

        string[] elements = contenu.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        int index = 0;

        if (elements[index] != "OFF")
        {
            Debug.LogError("Format OFF invalide");
            return;
        }

        index++;

        int nbSommets = int.Parse(elements[index++]);
        int nbFaces = int.Parse(elements[index++]);

        int nbAretes = int.Parse(elements[index++]);

        meshData = new OFFMeshData();

        for (int i = 0; i < nbSommets; i++)
        {
            float x = float.Parse(elements[index++],
                CultureInfo.InvariantCulture);

            float y = float.Parse(elements[index++],
                CultureInfo.InvariantCulture);

            float z = float.Parse(elements[index++],
                CultureInfo.InvariantCulture);

            meshData.vertices.Add(new Vector3(x, y, z));
        }

        for (int i = 0; i < nbFaces; i++)
        {
            int nbPoints = int.Parse(elements[index++]);

            int[] face = new int[nbPoints];

            for (int j = 0; j < nbPoints; j++)
            {
                face[j] = int.Parse(elements[index++]);
            }

            meshData.faces.Add(face);
        }

        Debug.Log("Chargement OFF terminé !");
        Debug.Log("Sommets : " + meshData.vertices.Count);
        Debug.Log("Faces : " + meshData.faces.Count);

        OFFMeshProcessor processor = GetComponent<OFFMeshProcessor>();

        processor.meshData = meshData;

        processor.CentrerMaillage();
        processor.NormaliserMaillage();
        processor.CalculerNormales();

        CreerMeshUnity();
        
    }


    [ContextMenu("Tester Export OFF")]
    public void TesterExport()
    {
        Debug.Log("Debut du test d'exportation OFF");

        if (meshData == null)
        {
            Debug.LogError("Aucune donnee OFF chargee !");
            return;
        }

        if (meshData.faces.Count == 0)
        {
            Debug.LogError("Le maillage ne contient aucune face !");
            return;
        }

        OFFMeshExporter exporter = GetComponent<OFFMeshExporter>();
        OFFMeshProcessor processor = GetComponent<OFFMeshProcessor>();

        if (exporter == null || processor == null)
        {
            Debug.LogError("OFFMeshExporter ou OFFMeshProcessor manquant !");
            return;
        }

        Debug.Log("Nombre de faces avant suppression : " +
                  meshData.faces.Count);

        exporter.meshData = meshData;
        processor.meshData = meshData;

        exporter.SupprimerFaces();

        Debug.Log("Nombre de faces apres suppression : " +
                  meshData.faces.Count);

        processor.CalculerNormales();

        CreerMeshUnity();

        exporter.ExporterOFF();

        Debug.Log("Test d'exportation termine !");
    }

    
    void CreerMeshUnity()
    {
        Mesh mesh = new Mesh();

        List<Vector3> sommets = new List<Vector3>();
        List<Vector3> normales = new List<Vector3>();
        List<int> triangles = new List<int>();

        foreach (int[] face in meshData.faces)
        {
            Vector3 normale = Vector3.zero;

            if (meshData.normals.Count == meshData.faces.Count)
            {
                normale = meshData.normals[
                    triangles.Count / 3
                ];
            }

            for (int i = 0; i < 3; i++)
            {
                sommets.Add(meshData.vertices[face[i]]);
                normales.Add(normale);
                triangles.Add(sommets.Count - 1);
            }
        }

        mesh.SetVertices(sommets);
        mesh.SetTriangles(triangles, 0);
        mesh.SetNormals(normales);

        GetComponent<MeshFilter>().mesh = mesh;
    }

}
