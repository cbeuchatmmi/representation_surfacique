# TP1 - Représentations Surfaciques

## Initialisation du projet
Téléchargez le fichier .zip et ouvrez le via Unity
Une fois le projet lancé vérifiez d'être dans la scene "Scene_Modelisation", si ce n'est pas le cas vous la trouverez dans 'Assets\Scenes\'

Vérifiez que les gameObject ont leurs scripts associés : 

- Plan = PlanGenerator
- Cylindre = CylindreGenerator
- Sphere = SphereGenerator
- Cone = ConeGenerator
- Pacman = SphereGenerator2

## Description du projet

Le projet permet de générer plusieurs formes géométriques 

### Plan
Plan est un gameObject, possèdant un script PlanGenerator qui modélise le plan en 3D via plusieurs facettes.
PlanGenerator a 3 variables modifiable :
  - Nb_Lignes : qui influe le nombre de ligne du plan
  - NB_Colonnes : qui influe le nombre de colonne du plan
  - Taille : qui influe la taille des cases

### Cylindre
Cylindre est un gameObject, possèdant un script CylindreGenerator qui modélise le Cylindre en 3D via plusieurs facettes.
CylindreGenerator a 3 variables modifiable : 
  Rayon : qui influe la taille du rayon
  Hauteur : qui influe la hauteur
  Nb Méridiens : qui influe sur le nombre de sommet qui compose le périmètre du cercle

### Sphere
Sphere est un gameObject, possèdant un script SphereGenerator qui modélise le Sphere en 3D via plusieurs facettes.
SphereGenerator a 3 variables modifiable : 
  Rayon : qui influe la taille du rayon
  Nb Paralleles : qui influe le nombre de parallele sur la sphere
  Nb Méridiens : qui influe sur le nombre de méridiens sur la sphere
  
### Cone
Cone est un gameObject, possèdant un script ConeGenerator qui modélise le Cone en 3D via plusieurs facettes.
ConeGenerator a 3 variables modifiable : 
  Rayon : qui influe la taille du rayon
  Hauteur : qui influe la hauteur
  Hauteur Troncature : qui influe sur la hauteur de la troncature du cone 
  Nb Méridiens : qui influe sur le nombre de sommet qui compose le périmètre du cercle
  
### Pacman
Pacman est un gameObject, possèdant un script SphereGenerator2 qui modélise une sphere tronquée en 3D via plusieurs facettes.
SphereGenerator2 a 3 variables modifiable : 
  Rayon : qui influe la taille du rayon
  Nb Paralleles : qui influe le nombre de parallele sur la sphere
  Nb Méridiens : qui influe sur le nombre de méridiens sur la sphere
  Angle Ouverture : qui influe sur l'angle de la Troncature

# TP2 - Ouverture et sauvegarde de fichiers OFF

## Initialisation du projet

Téléchargez le fichier .zip et ouvrez le via Unity
Une fois le projet lancé vérifiez d'être dans la scene "TP2", si ce n'est pas le cas vous la trouverez dans 'Assets\Scenes\'

Vérifiez que les gameObject ont leurs scripts associés : 

- GameObject = OFFMeshExport, OFFMeshLoader, OFFMeshProcessor

## Vérifier la bonne exécution des exercices

Regardez dans la console l'exécution de toutes les fonctions de chaque exercice

