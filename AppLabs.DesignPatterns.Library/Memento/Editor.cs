namespace AppLabs.DesignPatterns.Library.Memento;

public class Editor
{
    public string Content { get; set; }

    public EditorState CreateState()
    {
        return new EditorState {Content = Content};
    }
    
    public void Restore(EditorState state)
    {
        Content = state.Content;
    }
    
}