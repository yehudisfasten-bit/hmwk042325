using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace hmwk042325.data
{
    public class Ad
    {
        public int Id {  get; set; }
        public DateTime Date { get; set; }
        public string PhoneNumber { get; set; }
        public string Description   { get; set; }
        public int PersonId {  get; set; }
    }
}
