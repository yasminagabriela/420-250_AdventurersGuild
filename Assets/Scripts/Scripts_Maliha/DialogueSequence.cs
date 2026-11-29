// Règles de progression d'un dialogue : quelle ligne afficher et quand il est terminé
public class DialogueSequence
{
    // Un array de string : on peut juste lire 
    private readonly string[] lines;
    private int index = -1;   // -1 = le dialogue n'est pas commencé

    public DialogueSequence(string[] lines)
    {
        this.lines = lines ?? new string[0];
    }

    public bool IsActive => index >= 0 && index < lines.Length;

    public bool IsFinished => lines.Length > 0 && index >= lines.Length;

    public string CurrentLine => IsActive ? lines[index] : null;

    // Commence à la première ligne. Renvoie false s'il n'y a aucune ligne.
    public bool Begin()
    {
        if (lines.Length == 0)
            return false;

        index = 0;
        return true;
    }

    // Passe à la ligne suivante. Renvoie false quand il n'y a plus de ligne.
    public bool Next()
    {
        if (!IsActive)
            return false;

        index++;
        return IsActive;
    }

    // Interrompt le dialogue (ex. : le joueur s'éloigne)
    public void Cancel()
    {
        index = lines.Length;
    }
}