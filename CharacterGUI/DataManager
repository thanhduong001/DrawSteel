using System.Runtime.InteropServices;

public class StrManager
{
    private List<string> historyStack;
    private int histPos;

    StrManager() // Constructor
    {
        historyStack = new List<string> {};
        histPos = -1;
    }
    
    // --------------
    public void Update(string pIn)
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
    public string Val(bool pConOut=false)
    {
        if ( (-1 < histPos) & (histPos <= historyStack.Count()) )
        {
            if ( pConOut )
            {
                Console.WriteLine(historyStack[histPos]);
            }
            return historyStack[histPos];
        }
        else
        {
            Console.WriteLine(" History sync issue" );
            return "";
        }
    }

    // --------------
    public static void Main()
    {
        var aa = new StrManager();
        aa.Update( "frog" );
        var bb = aa.Val(true);
        aa.Update( "baby" );
        aa.Update( "jay" );
        bb = aa.Val(true);
        aa.Undo();
        bb = aa.Val(true);
        aa.Redo();
        bb = aa.Val(true);
    }
}