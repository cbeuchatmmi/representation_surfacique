
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CylindreGenerator : MonoBehaviour
{
    [Header("Parametres du cylindre")]

    // Rayon du cylindre
    public float rayon = 2f;

    // Hauteur du cylindre sur l'axe Y
    public float hauteur = 4f;

    // Nombre de méridiens
    // Nombre de segment qui va relier les deux périmètre des cercles
    // + Meridiens = le cercle sera plus rond
    public int nbMeridiens = 12;

    private Mesh mesh;


    void Start()
    {
        GenererCylindre();
    }


    void GenererCylindre()
    {
       // Au moins 3 méridiens pour avoir un mesh 3D
        nbMeridiens = Mathf.Max(3, nbMeridiens);

        // Au moins 0.01 de rayon pour pas qu'il soit nul
        rayon = Mathf.Max(0.01f, rayon);

        // Au moins 0.01 de hauteur pour pas qu'il soit nul
        hauteur = Mathf.Max(0.01f, hauteur);


        mesh = new Mesh();

        // Créé un tableau de vector3 contenant les coordonnées de tous les sommets
        Vector3[] vertices = new Vector3[nbMeridiens * 2 + 2];


        // Boucle qui parcourt chaque méridien du cylindre
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Calcul de l'angle en radians correspondant au méridien actuel
            float angle = 2f * Mathf.PI * i / nbMeridiens;


            // Calcul de la position X du sommet à l'aide du cosinus
            float x = rayon * Mathf.Cos(angle);

            // Calcul de la position Z du sommet à l'aide du sinus
            float z = rayon * Mathf.Sin(angle);


            // Création du sommet situé en bas du cylindre
            vertices[i * 2] = new Vector3(x, 0, z);

            // Création du sommet situé en haut du cylindre
            vertices[i * 2 + 1] = new Vector3(x, hauteur, z);
        }


        // Calcul de l'indice du sommet situé au centre du disque inférieur
        int centreBas = nbMeridiens * 2;

        //  Calcul de l'indice du sommet situé au centre du disque supéireur via centreBas 
        int centreHaut = centreBas + 1;


        // Création du sommet central du disque inférieur
        vertices[centreBas] = new Vector3(0, 0, 0);

        // Création du sommet central du disque supérieur
        vertices[centreHaut] = new Vector3(0, hauteur, 0);

        
        // Création d'un tableau qui contient les indices des sommets
        int[] triangles = new int[nbMeridiens * 12];


        // Compteur qui indique la position dans le tableau triangles
        int t = 0;


        // Boucle qui parcourt chaque méridien du cylindre
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Récupération du numéro du méridien suivant
            // Le modulo (%) permet de revenir à 0 lorsqu'on dépasse le dernier méridien
            
            int suivant = (i + 1) % nbMeridiens;


            // Récupération de l'indice du sommet inférieur du méridien actuel
            
            int bas1 = i * 2;

            // Récupération de l'indice du sommet supérieur du méridien actuel
            int haut1 = bas1 + 1;


            // Récupération de l'indice du sommet inférieur du méridien suivant
            int bas2 = suivant * 2;

            // Récupération de l'indice du sommet supérieur du méridien suivant
            int haut2 = bas2 + 1;
            
            // Création du premier triangle de la surface latérale
            triangles[t++] = bas1;
            triangles[t++] = haut1;
            triangles[t++] = bas2;
            
            // Création du deuxième triangle de la surface latérale
            triangles[t++] = bas2;
            triangles[t++] = haut1;
            triangles[t++] = haut2;
            
            // Création d'un triangle pour fermer le disque inférieur
            triangles[t++] = centreBas;
            triangles[t++] = bas1;
            triangles[t++] = bas2;
            
            // Création d'un triangle pour fermer le disque supérieur
            triangles[t++] = centreHaut;
            triangles[t++] = haut2;
            triangles[t++] = haut1;
        }


        // Transmet les coordonnées des sommets au Mesh
        mesh.vertices = vertices;

        // Transmet les indices des triangles au Mesh
        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }



    // Affichage des facettes dans la vue Scene de Unity
    // Les Gizmos permettent de visualiser les lignes du cylindre dans l'éditeur
    // Ils ne construisent pas le Mesh et ne sont pas nécessaires à son affichage
    void OnDrawGizmos()
    {
        // Vérifie que les paramètres permettent de dessiner un cylindre
        // Si une valeur est invalide, on arrête la fonction
        if (nbMeridiens < 3 || rayon <= 0 || hauteur <= 0)
            return;


        // Définit la couleur des lignes affichées par les Gizmos
        Gizmos.color = Color.black;


        // Boucle qui parcourt chaque méridien du cylindre
        for (int i = 0; i < nbMeridiens; i++)
        {
            // Calcul de l'angle du méridien actuel
            float angle1 = 2f * Mathf.PI * i / nbMeridiens;

            // Calcul de l'angle du méridien suivant
            // On utilise i + 1 pour obtenir le prochain méridien
            float angle2 = 2f * Mathf.PI * (i + 1) / nbMeridiens;


            // Calcul des coordonnées du sommet inférieur du méridien actuel
            Vector3 bas1 = new Vector3(
                rayon * Mathf.Cos(angle1), 0,
                rayon * Mathf.Sin(angle1));


            // Calcul des coordonnées du sommet supérieur du méridien actuel
            // On reprend la position du sommet inférieur
            // puis on ajoute la hauteur sur l'axe Y
            Vector3 haut1 = bas1 + Vector3.up * hauteur;


            // Calcul des coordonnées du sommet inférieur du méridien suivant
            Vector3 bas2 = new Vector3(
                rayon * Mathf.Cos(angle2), 0,
                rayon * Mathf.Sin(angle2));


            // Calcul des coordonnées du sommet supérieur du méridien suivant
            Vector3 haut2 = bas2 + Vector3.up * hauteur;



            // AFFICHAGE DES MERIDIENS

            // Dessine une ligne verticale entre le bas et le haut du méridien actuel
            // TransformPoint convertit les coordonnées locales en coordonnées dans le monde
            Gizmos.DrawLine(
                transform.TransformPoint(bas1),
                transform.TransformPoint(haut1));


            // AFFICHAGE DES CERCLES HAUT ET BAS

            // Dessine une ligne entre les deux sommets inférieurs
            // Cela permet de visualiser le contour inférieur du cylindre
            Gizmos.DrawLine(
                transform.TransformPoint(bas1),
                transform.TransformPoint(bas2));

            // Dessine une ligne entre les deux sommets supérieurs
            // Cela permet de visualiser le contour supérieur du cylindre
            Gizmos.DrawLine(
                transform.TransformPoint(haut1),
                transform.TransformPoint(haut2));



            // AFFICHAGE DE LA DIAGONALE

            // Dessine la diagonale de la facette latérale
            // Elle relie le sommet supérieur actuel au sommet inférieur suivant
            Gizmos.DrawLine(
                transform.TransformPoint(haut1),
                transform.TransformPoint(bas2));



            // AFFICHAGE DES RAYONS DES DISQUES

            // Dessine un rayon entre le centre inférieur du cylindre
            // et le sommet inférieur du méridien actuel
            Gizmos.DrawLine(
                transform.position,
                transform.TransformPoint(bas1));

            // Dessine un rayon entre le centre supérieur du cylindre
            // et le sommet supérieur du méridien actuel
            Gizmos.DrawLine(
                transform.position + transform.up * hauteur,
                transform.TransformPoint(haut1));
        }
    }
}
