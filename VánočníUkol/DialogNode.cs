namespace DialogSystem;


// Jeden uzel dialogu - co říká NPC a jaké má hráč možnosti odpovědí.
public class DialogNode
{
    public string Id { get; set; }                   
    public string NpcText { get; set; }               
    public List<DialogAnswer> Answers { get; set; }    
        
    public DialogNode()
    {
        Answers = new List<DialogAnswer>();
    }
}
