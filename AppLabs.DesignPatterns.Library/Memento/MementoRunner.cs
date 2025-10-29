namespace AppLabs.DesignPatterns.Library.Memento;

public class MementoRunner
{
    public void Run()
    {
        var editor = new Editor();
        var history = new History<EditorState>();
        
        editor.Content = "Hello World!";
        history.Push(editor.CreateState());
        
        editor.Content = "Hello World 2!";
        history.Push(editor.CreateState());
        
        editor.Content = "Hello World 3!";
        history.Push(editor.CreateState());
        
        editor.Restore(history.Pop());
        editor.Restore(history.Pop());
        editor.Restore(history.Pop());

        Console.WriteLine(editor.Content);
        
        
        var wordDocument = new WordDocument();
        var wordDocumentHistory = new History<WordDocumentState>();
        
        wordDocument.Content = "Content1";
        wordDocument.FontName = "Arial";
        wordDocument.FontSize = 12;
        wordDocumentHistory.Push(wordDocument.CreateState());
        
        wordDocument.Content = "Content2";
        wordDocument.FontName = "Arial";    
        wordDocument.FontSize = 12;
       
        
        wordDocument.Undo(wordDocumentHistory.Pop());
        
       
        Console.WriteLine(wordDocument.Content);
    }
}