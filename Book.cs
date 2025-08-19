using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wfLibrary
{
    public class Book
    {

        public string idbook {  get; set; }
        public string title { get; set; }
        public DateTime acqdate { get; set; }
        public int price { get; set; }
        public bool available { get; set; }

        public Book() { }
        public Book(string idbook, string title, DateTime acqdate, int price, bool available)
        {
            this.idbook = idbook;
            this.title = title;
            this.acqdate = acqdate;
            this.price = price;
            this.available = available;
        }

    }
}
