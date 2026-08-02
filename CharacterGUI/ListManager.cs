using System.Runtime.InteropServices;

public class ListManager
{
    private List<List<string>> historyStack;
    private int histPos;

    ListManager() // Constructor
    {
        historyStack = new List<List<string>> {};
        histPos = -1;
    }
    
    // --------------
    public void Update(List<string> pIn)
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
    public List<string> Val(bool pConOut=false)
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
            return new List<string> {};
        }
    }

    // --------------
    public static void Main()
    {
        var aa = new ListManager();
        aa.Update( new List<string> {"frog","blue"} );
        var bb = aa.Val(true);
        aa.Update( new List<string> {"frog","blue","crumpet"});
        aa.Update( new List<string> {"jay"} );
        bb = aa.Val(true);
        aa.Undo();
        bb = aa.Val(true);
        aa.Redo();
        bb = aa.Val(true);
    }
}