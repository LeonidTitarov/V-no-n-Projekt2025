using System;
using System.Collections.Generic;

namespace DialogSystem
{

    // Stará se o procházení dialogem - pamatuje si kde jsme a umožňuje posun.
    public class DialogManager
    {
        private Dialog _dialog;
        private DialogNode _currentNode;
        
        public DialogManager(Dialog dialog)
        {
            if (dialog == null)
            {
                Console.WriteLine("CHYBA: Dialog je null!");
                _dialog = null;
                _currentNode = null;
                return;
            }
            
            if (dialog.Nodes == null || dialog.Nodes.Count == 0)
            {
                Console.WriteLine("CHYBA: Dialog nemá žádné uzly!");
                _dialog = null;
                _currentNode = null;
                return;
            }
            
            
            
            _dialog = dialog;
            _currentNode = FindNode(dialog.StartNodeId);
            
            if (_currentNode == null)
            {
                Console.WriteLine($"CHYBA: Nenašel jsem startovní uzel s ID '{dialog.StartNodeId}'");
                Console.WriteLine($"Dostupné uzly: ");
                foreach (var node in dialog.Nodes)
                {
                    Console.WriteLine($"  - {node.Id}");
                }
            }
        }
        
        
        
        
        

        // Vrátí text, který právě říká NPC.
        public string GetNpcText()
        {
            if (_currentNode == null)
                return "";
            
            return _currentNode.NpcText ?? "";
        }
        
        
        
        // Vrátí seznam možných odpovědí hráče.
        public List<DialogAnswer> GetAvailableAnswers()
        {
            if (_currentNode == null)
                return new List<DialogAnswer>();
            
            return _currentNode.Answers ?? new List<DialogAnswer>();
        }
        
       
        // Vybere odpověď podle indexu a posune se na další uzel.
        // Vrací true pokud dialog pokračuje, false pokud skončil.
        public bool ChooseAnswer(int answerIndex)
        {
            if (_currentNode == null)
                return false;
            
            if (answerIndex < 0 || answerIndex >= _currentNode.Answers.Count)
                return false;
            
            DialogAnswer chosen = _currentNode.Answers[answerIndex];
            
            // Pokud odpověď končí dialog, nastavíme current na null
            if (chosen.EndsDialog)
            {
                _currentNode = null;
                return false;
            }
            
            // Jinak se přesuneme na další uzel
            _currentNode = FindNode(chosen.NextNodeId);
            return _currentNode != null;
        }
        
      
        // Zjistí, jestli dialog už skončil.
        public bool IsDialogEnded()
        {
            return _currentNode == null;
        }
        
       
        // Najde uzel podle ID v dialogu.
        private DialogNode FindNode(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId))
                return null;
            
            if (_dialog == null || _dialog.Nodes == null)
                return null;
            
            foreach (DialogNode node in _dialog.Nodes)
            {
                if (node != null && node.Id == nodeId)
                    return node;
            }
            
            return null;
        }
    }
}