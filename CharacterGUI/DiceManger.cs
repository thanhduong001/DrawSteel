namespace Dice;

public class DiceManager
{
    Random rand;
    int faces;
    double xx, yy, zz, xxd, yyd, zzd, ppd, qqd, rrd;
    double dt;

double ang1 = 2 * Math.PI / 10;
        
    double[,] d6 = { {1,1,1}, {1,-1,1}, {-1,1,1}, {-1,-1,1}, 
                        {1,1,-1}, {1,-1,-1}, {-1,1,-1}, {-1,-1,-1} };
    double[,] d10 = { {0,0,1}, {0,0,-1}, 
                        {Math.Cos(ang1*0),Math.Cos(ang1*0),h1}, 
                        {Math.Cos(ang1*2),Math.Cos(ang1*2),h1}, 
                        {Math.Cos(ang1*4),Math.Cos(ang1*4),h1}, 
                        {Math.Cos(ang1*6),Math.Cos(ang1*6),h1},
                        {Math.Cos(ang1*8),Math.Cos(ang1*8),h1},
                        {Math.Cos(ang1*1),Math.Cos(ang1*1),-h1}, 
                        {Math.Cos(ang1*3),Math.Cos(ang1*3),-h1}, 
                        {Math.Cos(ang1*5),Math.Cos(ang1*5),-h1},
                        {Math.Cos(ang1*7),Math.Cos(ang1*7),-h1}, 
                        {Math.Cos(ang1*9),Math.Cos(ang1*9),-h1}};
    double[,] d20 = {{}};
    double[,] dice;

    DiceManager(int pFaces)
    {
        rand = new Random();
        faces = pFaces;
        dt = 0.005;

        if ( faces = 6)
        {
            
        }
    }
    static Timestep()
    {
        xx += xxd * dt;
        yy += yyd * dt;
        zz += zzd * dt;

        if ( CheckBounce() )
        {
            Bounce();
        }
    }

    static Start()
    {
        xx = 0;
        yy = 0;
        zz = 5;
        pp = 0;
        qq = 0;
        rr = 0;
        Timestep();
    }

    bool CheckBounce()
    {
        return true;
    }

    static Bounce()
    {
        
    }

}
