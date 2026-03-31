namespace devoir_poo;

class Projet { 

    private String libelle; 

    private double note; 

 

    public void Init(String p_libelle, double p_note) { 

        libelle = p_libelle; 

        note = p_note; 

    } 

 

    public String GetLibelle() { 

        return libelle; 

    } 

 

    public double GetNote() { 

        return note; 

    } 

} 

 

class Etudiant { 

    private String nom; 

    private String prenom; 

    private Projet[] tabProjets = new Projet[20]; 

    private int nbProjets; 

 

    public void Init(String p_nom, String p_prenom) { 

        nom = p_nom; 

        prenom = p_prenom; 

        nbProjets = 0; 

    } 

 

    public String GetNom() { 

        return nom; 

    } 

 

    public String GetPrenom() { 

        return prenom; 

    } 

 

    public int GetNbProjets() { 

        return nbProjets; 

    } 

 

    public void AjouterProjet(Projet p_leProjet) { 

        tabProjets[nbProjets] = p_leProjet; 

        nbProjets++; 

    } 

 

    public double GetMoyenne() { 

        double somme = 0; 

 

        for (int i = 0; i < nbProjets; i++) { 

            somme += tabProjets[i].GetNote(); 

        } 

 

        return somme / nbProjets; 

    } 

 

    public Projet MeilleurProjet() { 

        Projet meilleur = tabProjets[0]; 

 

        for (int i = 1; i < nbProjets; i++) { 

            if (tabProjets[i].GetNote() > meilleur.GetNote()) { 

                meilleur = tabProjets[i]; 

            } 

        } 

 

        return meilleur; 

    } 

} 

 

public class Main { 

    public static void main(String[] args) { 

 

        Etudiant etu = new Etudiant(); 

        etu.Init("Martinez", "Jean"); 

 

        Projet p = new Projet(); 

        p.Init("Gestion des étudiants", 17.5); 

 

        etu.AjouterProjet(p); 

 

        System.out.println("Nom : " + etu.GetNom()); 

        System.out.println("Prénom : " + etu.GetPrenom()); 

        System.out.println("Moyenne : " + etu.GetMoyenne()); 

 

        Projet meilleur = etu.MeilleurProjet(); 

        System.out.println("Meilleur projet : " + meilleur.GetLibelle()); 

    } 

} 