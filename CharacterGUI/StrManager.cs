public class StrManager
{
    private List<string> historyStack;
    private int histPos;

    StrManager() // Constructor
    {
        histPos = -1;
        historyStack = new List<string> {};
    }
    
    // --------------
    public void Update(string pIn)
    {
        histPos += 1;
        historyStack.Insert(histPos, pIn);
        if ( histPos < historyStack.Count())
        {
            historyStack.RemoveRange(histPos, historyStack.Count())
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
            Console.WriteLine("End of history");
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
            Console.WriteLine("History sync issue");
            return "";
        }
    }

    // --------------
    public static void Main()
    {
        var aa = new StrManager();
        aa.Update("frog");
        aa.Val(true);
    }
}