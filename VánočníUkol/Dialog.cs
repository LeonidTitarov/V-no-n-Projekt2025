namespace DialogSystem;


// Celý dialog - obsahuje všechny uzly a označuje, kterým začínáme.

public class Dialog
{
    public string StartNodeId { get; set; }            
    public List<DialogNode> Nodes { get; set; }         
        
    public Dialog()
    {
        Nodes = new List<DialogNode>();
    }
}