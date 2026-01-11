namespace DialogSystem;

public class DialogAnswer
{
    
    // Reprezentuje jednu odpověď hráče v dialogu.
    // Každá odpověď má text a buď vede na další uzel, nebo končí dialog.
    
        public string Text { get; set; }             
        public string NextNodeId { get; set; }        
        
        public bool EndsDialog => string.IsNullOrEmpty(NextNodeId);
    }


