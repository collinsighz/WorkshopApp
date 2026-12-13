namespace WorkshopApp
{
    public class Hourly
    {
        public double[] temperature_2m{get;set;}
    }

    public class Weatherdata
    {
        public Hourly hourly{get;set;}=new Hourly();
    }
}