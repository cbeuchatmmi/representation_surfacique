
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ConeGenerator : MonoBehaviour
{
    [Header("Parametres du cone")]

    // Rayon du cercle inférieur du cône
    public float rayon = 2f;

    // Hauteur totale du cône
    public float hauteur = 4f;

    // Hauteur à laquelle on coupe le cône depuis sa base
    // Si cette valeur est égale à hauteur, le cône est complet
    // Si cette valeur est inférieure à hauteur, le cône est tronqué
    [Tooltip("Hauteur du plan de coupe depuis la base. " +
             "Egale a hauteur pour un cone complet.")]
    public float hauteurTroncature = 4f;

    // Nombre de méridiens qui divisent le cône autour de son axe vertical
    public int nbMeridiens = 16;


    void Start()
    {
        GenererCone();
    }


    void GenererCone()
    {

        // Au minimum 0.01 de rayon pour éviter un cône sans largeur
        rayon = Mathf.Max(0.01f, rayon);

        // Au moins une hauteur de 0.01 pour éviter un cône sans hauteur
        hauteur = Mathf.Max(0.01f, hauteur);

        // Au moins 3 méridiens pour pouvoir construire le cône
        nbMeridiens = Mathf.Max(3, nbMeridiens);


        // Clamp limite une valeur entre deux bornes
        hauteurTroncature = Mathf.Clamp(
            hauteurTroncature, 0f, hauteur
        );


        // Stocke la hauteur de coupe dans une variable
        float hauteurCoupe = hauteurTroncature;
        
        // Calcul du rayon du cercle supérieur dans le cas d'un cône tronqué
        float rayonHaut = rayon *
            (hauteur - hauteurCoupe) / hauteur;

        
        // Vérifie si le cône est complet ou tronqué
        bool coneComplet = hauteurCoupe >= hauteur;

        Mesh mesh = new Mesh();

      

        // Indice du premier sommet supérieur
        int debutHaut = nbMeridiens;

        // Indice du sommet central du disque inférieur
        int indexCentreBas = nbMeridiens * 2;

        // Indice du sommet central du disque supérieur
        int indexCentreHaut = indexCentreBas + 1;


        // Calcul du nombre total de sommets nécessaires
        int nombreSommets = coneComplet
            ? nbMeridiens * 2 + 1
            : nbMeridiens * 2 + 2;


        // Créé un tableau de Vector3 contenant les coordonnées de tous les sommets
        Vector3[] vertices = new Vector3[nombreSommets];

        
        // Boucle qui parcourt chaque méridien du cercle inférieur
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Calcul de l'angle en radians correspondant au méridien actuel
            float angle = 2f * Mathf.PI * i / nbMeridiens;

            // Calcul de la position X du sommet à l'aide du cosinus
            float x = rayon * Mathf.Cos(angle);

            // Calcul de la position Z du sommet à l'aide du sinus
            float z = rayon * Mathf.Sin(angle);


            // Création du sommet du cercle inférieur
            vertices[i] = new Vector3(x, 0, z);
        }

        
        // Vérifie si le cône est complet
        if (coneComplet)
        {
            // Création du sommet unique situé en haut du cône
            vertices[debutHaut] = new Vector3(0, hauteur, 0);
        }
        else
        {
            // Si le cône est tronqué, on doit créer un cercle supérieur
            for (int i = 0; i < nbMeridiens; i++)
            {
                // Calcul de l'angle en radians du sommet actuel
                float angle = 2f * Mathf.PI * i / nbMeridiens;


                // Calcul de la position X du sommet supérieur
                float x = rayonHaut * Mathf.Cos(angle);

                // Calcul de la position Z du sommet supérieur
                float z = rayonHaut * Mathf.Sin(angle);


                // Création du sommet du cercle supérieur
                vertices[debutHaut + i] = new Vector3(x, hauteurCoupe, z);
            }
        }

        
        // Création du sommet situé au centre du disque inférieur
        vertices[indexCentreBas] = Vector3.zero;

        
        // Vérifie si le cône est tronqué
        if (!coneComplet)
        {
            // Création du sommet central du disque supérieur
            vertices[indexCentreHaut] = new Vector3(0, hauteurCoupe, 0);
        }

        // Calcul du nombre de triangles nécessaires
        int nombreTriangles = coneComplet ? nbMeridiens * 2 : nbMeridiens * 4;


        // Création d'un tableau qui contient les indices des sommets
        int[] triangles = new int[nombreTriangles * 3];


        // Compteur qui indique à quelle position du tableau triangles
       int t = 0;

       
        // Boucle qui parcourt chaque méridien du cône
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Récupération du numéro du méridien suivant
            int suivant = (i + 1) % nbMeridiens;

            // Récupération de l'indice du sommet inférieur actuel
            int bas1 = i;

            // Récupération de l'indice du sommet inférieur suivant
            int bas2 = suivant;
            

            // Vérifie si le cône est complet ou tronqué
            if (coneComplet)
            {
                // Récupération de l'indice de la pointe du cône
                int pointe = debutHaut; 
                
                // Création d'un triangle latéral
                triangles[t++] = bas1;
                triangles[t++] = pointe;
                triangles[t++] = bas2;
            }
            else
            {
                // Récupération de l'indice du sommet supérieur actuel
                int haut1 = debutHaut + i;

                // Récupération de l'indice du sommet supérieur suivant
                int haut2 = debutHaut + suivant;

                // Création du premier triangle de la surface latérale
               triangles[t++] = bas1;
                triangles[t++] = haut1;
                triangles[t++] = bas2;

                // Création du deuxième triangle de la surface latérale
                triangles[t++] = bas2;
                triangles[t++] = haut1;
                triangles[t++] = haut2;
                
                // Création d'un triangle pour fermer le disque supérieur
                triangles[t++] = indexCentreHaut;
                triangles[t++] = haut2;
                triangles[t++] = haut1;
            }

            // Création d'un triangle pour fermer le disque inférieur
            triangles[t++] = indexCentreBas;
            triangles[t++] = bas1;
            triangles[t++] = bas2;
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
