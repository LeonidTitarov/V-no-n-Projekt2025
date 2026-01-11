using System;
using System.Collections.Generic;
using System.IO;

namespace DialogSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Cesta do hlavní složky projektu
            string projectPath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            string filePath = Path.Combine(projectPath, "dialog.json");
            
            
            CreateExampleDialog(filePath);
            
            Dialog dialog = DialogFileManager.LoadDialog(filePath);
            
            if (dialog == null)
            {
                Console.WriteLine(" Nepodařilo se načíst dialog!");
                return;
            }
            
            Console.WriteLine($"Dialog načten: {dialog.Nodes.Count} uzlů, start: {dialog.StartNodeId}");
            RunDialog(dialog);
        }
  
        /// Vytvoří ukázkový dialog a uloží ho do souboru.
        static void CreateExampleDialog(string filePath)
        {
            Dialog dialog = new Dialog
            {
                StartNodeId = "start",
                Nodes = new List<DialogNode>
                {
                    // První uzel - pozdrav
                    new DialogNode
                    {
                        Id = "start",
                        NpcText = "Ahoj dobrodruh! Potřebuji tvou pomoc. Můžeš mi pomoci najít ztracený meč?",
                        Answers = new List<DialogAnswer>
                        {
                            new DialogAnswer { Text = "Ano, rád ti pomohu!", NextNodeId = "help_yes" },
                            new DialogAnswer { Text = "Co za to dostanu?", NextNodeId = "reward_question" },
                            new DialogAnswer { Text = "Ne, nemám čas.", NextNodeId = null }
                        }
                    },
                    
                    // Uzel když hráč souhlasí
                    new DialogNode
                    {
                        Id = "help_yes",
                        NpcText = "Skvělé! Meč jsem ztratil někde v lese na severu. Dej mi vědět, až ho najdeš!",
                        Answers = new List<DialogAnswer>
                        {
                            new DialogAnswer { Text = "Jasně, jdu na to!", NextNodeId = null },
                            new DialogAnswer { Text = "Počkat, co za to dostanu?", NextNodeId = "reward_question" }
                        }
                    },
                    
                    // Uzel když se hráč ptá na odměnu
                    new DialogNode
                    {
                        Id = "reward_question",
                        NpcText = "Dám ti 100 zlatých! Je to moc vzácný meč, na kterém mi velmi záleží.",
                        Answers = new List<DialogAnswer>
                        {
                            new DialogAnswer { Text = "Dobře, zkusím ho najít.", NextNodeId = "help_yes" },
                            new DialogAnswer { Text = "To je málo. Nashledanou.", NextNodeId = null }
                        }
                    }
                }
            };
            
            DialogFileManager.SaveDialog(dialog, filePath);
            Console.WriteLine($"✓ Ukázkový dialog byl uložen do: {filePath}\n");
        }
        
     
        /// Spustí dialog - zobrazuje text NPC, odpovědi a zpracovává volby hráče.
        static void RunDialog(Dialog dialog)
        {
            DialogManager manager = new DialogManager(dialog);
            
            // Kontrola jestli se DialogManager vytvořil správně
            if (manager.IsDialogEnded())
            {
                Console.WriteLine("CHYBA: Dialog nemohl být spuštěn!");
                return;
            }
            
            Console.WriteLine("=== DIALOG ZAČÍNÁ ===\n");
            
            while (!manager.IsDialogEnded())
            {
                // Zobrazíme co říká NPC
                Console.WriteLine($"NPC: {manager.GetNpcText()}\n");
                
                // Zobrazíme možné odpovědi
                List<DialogAnswer> answers = manager.GetAvailableAnswers();
                for (int i = 0; i < answers.Count; i++)
                {
                    Console.WriteLine($"  [{i + 1}] {answers[i].Text}");
                }
                
                // Necháme hráče vybrat
                Console.Write("\nTvá volba: ");
                string input = Console.ReadLine();
                
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= answers.Count)
                {
                    Console.WriteLine($"\nTy: {answers[choice - 1].Text}\n");
                    
                    bool continues = manager.ChooseAnswer(choice - 1);
                    
                    if (!continues)
                    {
                        Console.WriteLine("=== DIALOG SKONČIL ===");
                    }
                    else
                    {
                        Console.WriteLine("---\n");
                    }
                }
                else
                {
                    Console.WriteLine("Neplatná volba! Zkus to znovu.\n");
                }
            }
        }
    }
}