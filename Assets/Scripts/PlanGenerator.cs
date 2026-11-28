
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]

public class PlanGenerator : MonoBehaviour
{

    [Header("Dimensions du plan")]
    // Nombre de ligne (en case)
    public int Nb_Lignes = 10;
    // Nombre de colonne (en case)
    public int Nb_Colonnes = 10;
    
    // Taille d'une case
    public float Taille = 1f;
    
    
    void Start()
    {
        GenererPlan();
    }


    void GenererPlan()
    {
        // Création d'un nouveau Mesh vide
        Mesh mesh = new Mesh();
        

        // Créé un tableau de vector3 contenant les coordonnées de tous les sommets
        Vector3[] vertices = new Vector3[
            //On ajoute +1
            //le nombre de case = nombre de sommet + 1 sommet pour fermer la dernière case 
            (Nb_Lignes + 1) * (Nb_Colonnes + 1)
        ];

        
        //Compteur pour parcourir le tableau
        int index = 0;


        // Boucle qui parcourt les lignes selon l'axe Z
        for (int z = 0; z <= Nb_Lignes; z++)
        {
            // Boucle qui parcourt les lignes selon l'axe X
            for (int x = 0; x <= Nb_Colonnes; x++)
            {
                // Création d'un sommet via ses coordonnées X, Y, Z
                // On multiplie X et Z par la taille pour avoir le bon espacement entre les deux sommets
                vertices[index] = new Vector3(
                    x * Taille,
                    0,
                    z * Taille
                );

                index++;
            }
        }


        // Création d'un tableau qui contient les indices des sommets qui vont construire les triangles
        int[] triangles = new int[
            Nb_Lignes * Nb_Colonnes * 6
        ];

        //Compteur qui enregistre les indices des sommets
        int triangleIndex = 0;


        // Boucle qui parcourt chaque ligne de cases du plan en Z
        for (int z = 0; z < Nb_Lignes; z++)
        {
            // Boucle qui parcourt chaque colonne de cases du plan en X
            for (int x = 0; x < Nb_Colonnes; x++)
            {
                // Récupére les indices des quatre sommets d'une case
                // a : sommet en haut à gauche.
                // b : sommet en haut à droite.
                // c : sommet en bas à gauche.
                // d : sommet en bas à droite.
                
                int a = z * (Nb_Colonnes + 1) + x;
                int b = a + 1;
                int c = a + Nb_Colonnes + 1;
                int d = c + 1;
                
                // Créé le premier triangle en reliant les sommets a, c et b
                
                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = b;


                // Créé le second triangle en reliant les sommets b, c et d
               
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;
                triangles[triangleIndex++] = d;
            }
        }


        // Transmet les coordonnées des sommets au Mesh.
        mesh.vertices = vertices;

        // Transmet les indices des triangles au Mesh.
        mesh.triangles = triangles;
        
        mesh.RecalculateNormals();
        
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
