using System;
using System.Collections.Generic;

namespace SimpleTennis
{
    public class TennisBag
    {
        
        static void Main(string[] args)
        {
            
            TennisBag myTennis = new TennisBag();

            
            myTennis.CheckBag();
        }

        
        public void CheckBag()
        {
            
            List<string> rackets = new List<string>();

            rackets.Add("Wilson");
            rackets.Add("Head");
            rackets.Add("Babolat");

            
            for (int i = 0; i < rackets.Count; i++)
            {
                
                if (rackets[i] == "Babolat")
                {
                    Console.WriteLine("Βρήκα τη Babolat! Έτοιμος για αγώνα!");
                }
                else
                {
                    Console.WriteLine(rackets[i]);
                }
            }
        }
    }
}
