using System.Runtime.InteropServices;

namespace CharacterGUI {
public class DictManager
{
    private List<Dictionary<string, int>> historyStack;
    private int histPos;

    DictManager() // Constructor
    {
        historyStack = new List<Dictionary<string, int>> {};
        histPos = -1;
    }
    
    // --------------
    public void Update(Dictionary<string, int> pIn)
    {
        histPos += 1;
        historyStack.Insert(histPos, pIn);

        if ( histPos+1 < historyStack.Count() )
        {
            historyStack.RemoveRange( histPos+1, historyStack.Count() );
        }
    }
    public void Undo()
    {
        if ( histPos > 0 )
        {
            histPos -= 1;
        }
        else
        {
            Console.WriteLine( "End of history") ;
        }
    }
    public void Redo()
    {
        if ( histPos < historyStack.Count() )
        {
            histPos += 1;
        }
        else
        {
            Console.WriteLine("End of history");
        }
    }
    public Dictionary<string, int> Val(bool pConOut=false)
    {
        if ( (-1 < histPos) & (histPos <= historyStack.Count()) )
        {
            if ( pConOut )
            {
                Console.WriteLine(string.Join("\t", historyStack[histPos]));
            }
            return historyStack[histPos];
        }
        else
        {
            Console.WriteLine(" History sync issue" );
            return new Dictionary<string, int> {};
        }
    }

    // --------------
    public static void Main()
    {
        var aa = new DictManager();
        aa.Update( new Dictionary<string, int> {{"frog", 1}, {"jay", 2}} );
        var bb = aa.Val(true);
        aa.Update( new Dictionary<string, int> {{"ring", 1}, {"horn", 2}} );
        aa.Update( new Dictionary<string, int> {{"jay", 3}, {"jack", 4}});
        bb = aa.Val(true);
        aa.Undo();
        bb = aa.Val(true);
        aa.Redo();
        bb = aa.Val(true);
        Console.WriteLine("done");
    }
}
}