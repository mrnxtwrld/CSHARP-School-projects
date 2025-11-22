using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Parcel_Tracker
{
    // custom class repreaenting a parcel
    class Parcel
    {
     // define 3 fields (length, width, height)
     public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get;set
              ;
        }
     // constructor to initialize the above
     public Parcel(int l, int w, int h)
        {
            Length = l;
            Width = w;
            Height = h;
        }
     // operator overloading: combine the dimensions of two parcels
     public static Parcel operator + (Parcel a, Parcel b)
        {
            return new Parcel
            (
                a.Length + b.Length, //combines the length
                Math.Max(a.Width, b.Width),// max width taken
                Math.Max(a.Height, b.Height)// max height taken
            );
        }
    }
}
