
using UnityEngine;

// Indique que l'objet doit obligatoirement posséder un MeshFilter et un MeshRenderer.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SphereGenerator2 : MonoBehaviour
{
    [Header("Parametres de la sphere")]

    // Rayon de la sphère.
    public float rayon = 2f;

    // Nombre de divisions horizontales de la sphère.
    public int nbParalleles = 12;

    // Nombre de divisions autour de l'axe vertical.
    public int nbMeridiens = 16;

    [Header("Troncature")]

    // Angle de la partie retirée de la sphère, exprimé en degrés.
    [Range(0f, 180f)]
    public float angleOuverture = 60f;

    void Start()
    {
        GenererSphere();
    }

    void GenererSphere()
    {
        // Avoir au moins 2 parallèles
        nbParalleles = Mathf.Max(2, nbParalleles);

        // Avoir au moins 3 méridiens
        nbMeridiens = Mathf.Max(3, nbMeridiens);

        // Avoir au moins 0.01 de rayon 
        rayon = Mathf.Max(0.01f, rayon);

        // Limite l'angle d'ouverture entre 0 et 180 degrés
        angleOuverture = Mathf.Clamp(angleOuverture, 0f, 180f);

        // Vérifie si la sphère est complète.
        bool sphereComplete = angleOuverture <= 0.001f;

        // Calcule l'angle qui sera conservé sur la sphère
        float angleConserve = 360f - angleOuverture;

        // Calcule l'angle de départ de la partie conservée
        float angleDebut = angleOuverture / 2f;

        // Conversion des angles de degrés en radians.
        float debut = angleDebut * Mathf.Deg2Rad;
        float ouverture = angleConserve * Mathf.Deg2Rad;

        Mesh mesh = new Mesh();

        // Chaque parallèle possède nbMeridiens + 1 sommets
       int largeur = nbMeridiens + 1;

        // Calcule le nombre de sommets de la sphère.
        int nombreSommets = 2 + (nbParalleles - 1) * largeur;

        // Calcul l'indice qui sera utilisé pour le centre des deux surfaces de fermeture
        int centre = nombreSommets;

        // Si la sphère est tronquée, on ajoute un sommet pour fermer
        if (!sphereComplete)
            nombreSommets++;

        // Tableau contenant les positions de tous les sommets
        Vector3[] vertices = new Vector3[nombreSommets];
        
        // Le pôle Nord est placé à l'indice 0.
        int poleNord = 0;

        // Position du pôle Nord : au-dessus de l'origine
        vertices[poleNord] = new Vector3(0, rayon, 0);

   
        // Parcourt les parallèles de la sphère
        for (int j = 1; j < nbParalleles; j++)
        {
            // Calcule l'angle vertical du parallèle
            float theta = Mathf.PI * j / nbParalleles;

            // Parcourt les méridiens
            for (int i = 0; i <= nbMeridiens; i++)
            {
                // Calcule l'angle horizontal du sommet
                float phi = debut +
                    ouverture * i / nbMeridiens;

                // Calcule la position X du sommet
                float x = rayon * Mathf.Sin(theta) * Mathf.Cos(phi);

                // Calcule la hauteur Y du sommet
                float y = rayon * Mathf.Cos(theta);

                // Calcule la position Z du sommet
                float z = rayon * Mathf.Sin(theta) * Mathf.Sin(phi);

                // Calcule l'indice du sommet dans le tableau
                int index = 1 + (j - 1) * largeur + i;

                // Enregistre la position du sommet
                vertices[index] = new Vector3(x, y, z);
            }
        }
        
        // Le pôle Sud est normalement le dernier sommet
        int poleSud = nombreSommets - 1;

        // Si la sphère est tronquée, le dernier sommet est réservé au centre des surfaces de fermeture
        if (!sphereComplete)
            poleSud--;

        // Position du pôle Sud sous l'origine
        vertices[poleSud] = new Vector3(0, -rayon, 0);

        // CENTRE DES SURFACES DE FERMETURE

        // Si la sphère est tronquée, on place le centre des deux surfaces de fermeture à l'origine
        if (!sphereComplete)
            vertices[centre] = Vector3.zero;
        
        // Calcule le nombre de triangles nécessaires pour construire la surface extérieure de la sphère

        int trianglesSurface = 2 * nbMeridiens * (nbParalleles - 1);

        // Calcule le nombre de triangles nécessaires pour fermer les deux côtés de la sphère tronqué
        int trianglesFermeture = sphereComplete ? 0 : 2 * nbParalleles;

        // Crée le tableau contenant les indices des triangles
        int[] triangles = new int[ (trianglesSurface + trianglesFermeture) * 3];

        // Variable permettant de remplir le tableau des triangles
        int t = 0;

        // Parcourt les zones entre les différents parallèles
        for (int j = 0; j < nbParalleles - 2; j++)
        {
            // Parcourt les méridiens
            for (int i = 0; i < nbMeridiens; i++)
            {
                // Indice du sommet supérieur
                int haut = 1 + j * largeur + i;

                // Indice du sommet suivant sur le même parallèle
                int hautSuivant = haut + 1;

                // Indice du sommet inférieur
                int bas = 1 + (j + 1) * largeur + i;

                // Indice du sommet suivant sur le parallèle inférieur
                int basSuivant = bas + 1;

                // Premier triangle entre les deux parallèles
                triangles[t++] = haut;
                triangles[t++] = hautSuivant;
                triangles[t++] = bas;

                // Deuxième triangle entre les deux parallèles
                triangles[t++] = hautSuivant;
                triangles[t++] = basSuivant;
                triangles[t++] = bas;
            }
        }

        // Relie le pôle Nord au premier parallèle
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Sommet actuel du premier parallèle
            int actuel = 1 + i;

            // Sommet suivant du premier parallèle
            int suivant = actuel + 1;

            // Crée un triangle entre le pôle Nord et deux sommets consécutifs du premier parallèle
            triangles[t++] = poleNord;
            triangles[t++] = suivant;
            triangles[t++] = actuel;
        }
        
        // Calcule l'indice du premier sommet du dernier parallèle
        int dernierParallele = 1 + (nbParalleles - 2) * largeur;

        // Relie le dernier parallèle au pôle Sud
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Sommet actuel du dernier parallèle
            int actuel = dernierParallele + i;

            // Sommet suivant du dernier parallèle
            int suivant = actuel + 1;

            // Crée un triangle entre le pôle Sud et deux sommets consécutifs du dernier parallèle
            triangles[t++] = poleSud;
            triangles[t++] = actuel;
            triangles[t++] = suivant;
        }


        // Si la sphère est tronquée, il faut fermer les deux côtés pour obtenir des surfaces planes
        if (!sphereComplete)
        {
            // On ferme les deux côtés avec des triangles reliant le centre aux méridiens

            // Parcourt les différentes hauteurs de la sphère
            for (int k = 0; k < nbParalleles; k++)
            {
                int point1;
                int point2;
                
                // Si on est au début, le premier point est le pôle Nord
                if (k == 0)
                    point1 = poleNord;
                else
                    // Sinon, on récupère le sommet du parallèle précédent
                    point1 = 1 + (k - 1) * largeur;

                // Si on est à la dernière étape, le deuxième point correspond au pôle Sud
                if (k + 1 == nbParalleles)
                    point2 = poleSud;
                else
                    // Sinon, on récupère le sommet du parallèle suivant
                    point2 = 1 + k * largeur;

                // Crée un triangle entre le centre et les deux points
                triangles[t++] = centre;
                triangles[t++] = point1;
                triangles[t++] = point2;
                
                int point3;
                int point4;

                // Si on est au début, le premier point est le pôle Nord
                if (k == 0)
                    point3 = poleNord;
                else
                    // Récupère le dernier sommet du parallèle précédent
                    point3 = 1 + (k - 1) * largeur + nbMeridiens;

                // Si on est à la dernière étape, le deuxième point correspond au pôle Sud
                if (k + 1 == nbParalleles)
                    point4 = poleSud;
                else
                    // Récupère le dernier sommet du parallèle suivant
                    point4 = 1 + k * largeur + nbMeridiens;

                // Crée un triangle entre le centre et les deux points du deuxième côté
                triangles[t++] = centre;
                triangles[t++] = point4;
                triangles[t++] = point3;
            }
        }


        // Envoie les positions des sommets au Mesh.
        mesh.vertices = vertices;

        // Envoie les triangles au Mesh.
        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }
}
