namespace AppLabs.DesignPatterns.Library.Memento;

public class WordDocument
{
    public string Content { get; set; }
    public string FontName { get; set; }
    public int FontSize { get; set; }
    
    public WordDocumentState CreateState()
    {
        return new WordDocumentState {Content = Content, FontName = FontName, FontSize = FontSize};
    }
    
    public void Undo(WordDocumentState state)
    {
        Content = state.Content;
        FontName = state.FontName;
        FontSize = state.FontSize;
    }
}