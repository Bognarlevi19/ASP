namespace Pizzarendeles.Models
{
    public class Repository
    {
        //egy listában fogjuk eltárolni a party visszajelzéseket:
        // private static List<GuestResponse> responses = new List<GuestResponse>(); ugyanaz mint alatta
        private static List<Pizzaadatok> responses = new();
        //könnyen bejárható a mögöttes adatszerkezet, legyen az akár egy lista
        //de a későbbiekben egy adatbázisból érkező adathalmaz (LINQ) is lehet
        //....
        public static IEnumerable<Pizzaadatok> Responses => responses;
        public static void AddResponse(Pizzaadatok response)
        {
            //consoleba visszajeltzés a fejlesztőnek
            Console.WriteLine("Rendelését készítjük... " + response.ToString());
            responses.Add(response);
        }
    }
}
