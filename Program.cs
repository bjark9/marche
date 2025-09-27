// See https://aka.ms/new-console-template for more information

// creéz un jeu de gestion de panier de fruits au marché à l'aide d'un tableau de chaînes de caractères
// l'utilisateur peut ajouter maximum 5 fruits, les retirer, les afficher et les rechercher
// gérez les doublons lors de l'ajout
// permettez à l'utilisateur de quitter le jeu via le menu

string[] panier = new string[5];

bool verifDoublons(string fruit)
{
    for (int i = 0; i < panier.Length; i++)
    {
        if (panier[i]==fruit)
        {
            Console.WriteLine("Ce fruit est déjà dans votre panier.");
            return true; // Le fruit existe déjà.
        }
    }
    return false;
}


bool panierPlein() // Return true si panier est plein, false si pas plein
{
    int i = 0;

    foreach (var article in panier)
    {
        if (article != null)
        {
            i++;
        }
    }

    if (i == 5)
    {
        return true;
    }
    else
    {
        return false;
    }
}


void ajouterUnFruit(string fruit)
{
    for (int i = 0; i < panier.Length; i++)
    {
        if (panier[i] == null)
        {
            panier[i] = fruit;
            return;
        }
    }
}


void retirerUnFruit(string fruit)
{
    for (int i = 0; i < panier.Length; i++)
    {
        if (panier[i] == fruit)
        {
            panier[i] = null;
            return;
        }
    }
    Console.WriteLine("Ce fruit n'est pas dans votre panier.");
}


void rechercherUnFruit(string fruit)
{
    for (int i = 0; i < panier.Length; i++)
    {
        if (panier[i] == fruit)
        {
            Console.WriteLine($"Le fruit {fruit} est dans votre panier avec index {i}");
            return;
        }
    }
    Console.WriteLine("Ce fruit n'est pas dans votre panier.");
}

bool gameState = true;
Console.WriteLine("Bienvenue dans le jeu du marché!");

while (gameState)
{
    Console.WriteLine("---------------------------------------------------------------");
    Console.WriteLine("Que voulez vous faire?");
    Console.WriteLine("Pour ajouter un fruit, taper '1'.");
    Console.WriteLine("Pour retirer un fruit, taper '2'.");
    Console.WriteLine("Pour afficher les produits dans le panier, taper '3'.");
    Console.WriteLine("Pour rechercher un fruit, taper '4'.");
    Console.WriteLine("Pour quitter le jeu, taper '5'.");
    string input = Console.ReadLine();
    if (!int.TryParse(input, out int action))
    {
        Console.WriteLine("Ceci n'est pas un chiffre.");
    }
    else
    {
        switch (action)
    {
        case 1:
            // Ajouter le fruit
            if (panierPlein() == true) // Panier plein
            {
                Console.WriteLine("Votre panier est plein, veuillez retirer un fruit.");
            }
            else
            {
                Console.WriteLine("Quel fruit voulez-vous ajouter?");
                var ajoutFruit = Console.ReadLine();
                if (verifDoublons(ajoutFruit)) // Doublons
                {
                    continue;
                }
                else
                {
                    ajouterUnFruit(ajoutFruit);
                }
            }
            break;
        case 2:
            // Retirer un fruit
            Console.WriteLine("Quel fruit voulez-vous retirer?");
            var retirerFruit = Console.ReadLine();
            retirerUnFruit(retirerFruit);
            break;
        case 3:
            // Afficher produits
            Console.WriteLine(string.Join(", ", panier));
            break;
        case 4:
            // Rechercher un fruit
            Console.WriteLine("Quel fruit voulez-vous rechercher?");
            var rechercherFruit = Console.ReadLine();
            rechercherUnFruit(rechercherFruit);
            break;
        case 5:
            // Quitter jeu
            gameState = false;
            break;
        default:
            Console.WriteLine("Option invalide. Veuillez choisir entre 1 et 5.");
            break;
    }
    }
}