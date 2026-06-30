class Quadro
{
    public int QuadroCicle()
    {
        int i = 2;
        int n = 1;
        while (i < 1000)
        {
            i *= 2;
            n++;
        }
        return n;
    }
}