
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SphereGenerator : MonoBehaviour
{
    [Header("Parametres de la sphere")]

    // Rayon de la sphère
    public float rayon = 2f;

    // Nombre de parallèles qui divisent la sphère du pôle Nord au pôle Sud
    public int nbParalleles = 12;

    // Nombre de méridiens qui divisent la sphère autour de son axe vertical
    public int nbMeridiens = 16;
    
    private Mesh mesh;


    void Start()
    {
        GenererSphere();
    }


    void GenererSphere()
    {
     

        // Au minimum 2 parallèles
       nbParalleles = Mathf.Max(2, nbParalleles);

        // Au minimum minimum 3 méridiens pour construire la sphère
        nbMeridiens = Mathf.Max(3, nbMeridiens);

        // Au moins 0.01 de rayon pour que la sphère ait un volume
        rayon = Mathf.Max(0.01f, rayon);
        
        mesh = new Mesh();
        
        // Calcul du nombre total de sommets nécessaires pour construire la sphère
        int nombreSommets = 2 + (nbParalleles - 1) * nbMeridiens;

        // Création d'un tableau de Vector3 contenant les coordonnées de tous les sommets
        Vector3[] vertices = new Vector3[nombreSommets];

        // Définition de l'indice du sommet du pôle Nord
        int poleNord = 0;

        // Création du sommet du pôle Nord
        vertices[poleNord] = new Vector3(0, rayon, 0);


        // Boucle qui parcourt les parallèles de la sphère
        for (int j = 1; j < nbParalleles; j++)
        {
            // Calcul de l'angle vertical theta en radians
            float theta = Mathf.PI * j / nbParalleles;
            
            // Boucle qui parcourt les méridiens du parallèle actuel
            for (int i = 0; i < nbMeridiens; i++)
            {
                // Calcul de l'angle horizontal en radians
                float phi = 2f * Mathf.PI * i / nbMeridiens;

                // Calcul de la position X du sommet
                float x = rayon * Mathf.Sin(theta) * Mathf.Cos(phi);

                // Calcul de la position Y du sommet
                float y = rayon * Mathf.Cos(theta);

                // Calcul de la position Z du sommet
                float z = rayon * Mathf.Sin(theta) * Mathf.Sin(phi);


                // Calcul de l'indice du sommet dans le tableau vertices
                int index = 1 + (j - 1) * nbMeridiens + i;


                // Création du sommet avec ses coordonnées X, Y et Z
                vertices[index] = new Vector3(x, y, z);
            }
        }

        
        // Calcul de l'indice du dernier sommet du tableau
        int poleSud = nombreSommets - 1;

        // Création du sommet du pôle Sud
        vertices[poleSud] = new Vector3(0, -rayon, 0);

        
        // Calcul du nombre total de triangles nécessaires pour la sphère
        int nombreTriangles = 2 * nbMeridiens * (nbParalleles - 1);


        // Création d'un tableau contenant les indices des sommets pour construire tous les triangles
        int[] triangles = new int[nombreTriangles * 3];


        // Compteur de l'élément actuel du tableau
        int t = 0;
        
        // Boucle qui parcourt les espaces entre les parallèles intermédiaires
        for (int j = 0; j < nbParalleles - 2; j++)
        {
            // Boucle qui parcourt chaque méridien
            for (int i = 0; i < nbMeridiens; i++)
            {
                // Récupération du numéro du méridien suivant
              int suivant = (i + 1) % nbMeridiens;


                // Récupération de l'indice du sommet actuel sur le parallèle supérieur
                int haut = 1 + j * nbMeridiens + i;

                // Récupération de l'indice du sommet suivant sur le parallèle supérieur
                int haut2 = 1 + j * nbMeridiens + suivant;


                // Récupération de l'indice du sommet actuel sur le parallèle inférieur
                int bas = 1 + (j + 1) * nbMeridiens + i;

                // Récupération de l'indice du sommet suivant sur le parallèle inférieur
                int bas2 = 1 + (j + 1) * nbMeridiens + suivant;
                
                // Création du premier triangle entre les deux parallèles
                triangles[t++] = haut;
                triangles[t++] = haut2;
                triangles[t++] = bas;

                // Création du deuxième triangle entre les deux parallèles
                triangles[t++] = haut2;
                triangles[t++] = bas2;
                triangles[t++] = bas;
            }
        }

        
        // Boucle qui parcourt chaque méridien du premier parallèle
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Récupération du numéro du méridien suivant
            int suivant = (i + 1) % nbMeridiens;


            // Récupération de l'indice du sommet actuel du premier parallèle
            int actuel = 1 + i;

            // Récupération de l'indice du sommet suivant du premier parallèle
            int prochain = 1 + suivant;


            // Création d'un triangle reliant le pôle Nord aux deux sommets voisins du premier parallèle
            triangles[t++] = poleNord;
            triangles[t++] = prochain;
            triangles[t++] = actuel;
        }



        // Calcul de l'indice du premier sommet du dernier parallèle
        int debutDernierParallele =
            1 + (nbParalleles - 2) * nbMeridiens;


        // Boucle qui parcourt chaque méridien du dernier parallèle
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Récupération du numéro du méridien suivant
            int suivant = (i + 1) % nbMeridiens;
            
            // Récupération de l'indice du sommet actuel du dernier parallèle
            int actuel = debutDernierParallele + i;

            // Récupération de l'indice du sommet suivant du dernier parallèle
            int prochain = debutDernierParallele + suivant;


            // Création d'un triangle reliant le pôle Sud aux deux sommets voisins du dernier parallèle
            triangles[t++] = poleSud;
            triangles[t++] = actuel;
            triangles[t++] = prochain;
        }

        // Transmet les coordonnées des sommets au Mesh
        mesh.vertices = vertices;

        // Transmet les indices des triangles au Mesh
        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
