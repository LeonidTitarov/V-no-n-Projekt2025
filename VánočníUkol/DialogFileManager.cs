using System.Text.Json;

namespace DialogSystem;


// Stará se o ukládání a načítání dialogů ze souborů ve formátu JSON.

public class DialogFileManager
{

    // Uloží dialog do souboru.
    public static void SaveDialog(Dialog dialog, string filePath)
    {
        string json = JsonSerializer.Serialize(dialog, new JsonSerializerOptions 
        { 
            WriteIndented = true  
        });
            
        File.WriteAllText(filePath, json);
    }
        

    // Načte dialog ze souboru.
    public static Dialog LoadDialog(string filePath)
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<Dialog>(json);
    }
}
    
