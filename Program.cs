using System.ComponentModel;
using System.Globalization;

namespace Assignment_5._1._3
{
    public class Equal
    {
         //create a method to check duplication 

        public bool Duplication ( int[] num)
        {
            //Use HashSet to mark the one we already seen 

            HashSet<int> seen = new HashSet<int>();

            // use for each loop to go through each number 

            foreach ( int n in num)
            {

                // if seen the number then add it 

                if (seen.Contains(n))
                    return true;

                seen.Add(n);
            }
            return false; 
         

        }



       



        




    }
}
